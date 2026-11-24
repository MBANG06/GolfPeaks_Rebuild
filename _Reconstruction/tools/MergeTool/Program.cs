using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

internal static class Program
{
    private static readonly Regex BadBody = new Regex(
        "Cpp2ILHelpers\\.NoteDecompilerIssue" +
        "|\\bunsafe\\b" +
        "|__BackingField" +
        "|Il2Cpp" +
        "|\\(\\s*[A-Za-z_][\\w.]*(?:<[^<>]*>)?\\s*\\*+\\s*\\)" +
        "|\\b(?:int|byte|void|object|char|uint|long|float|double|short|ushort|sbyte|bool|nuint|nint)\\s*\\*",
        RegexOptions.Compiled);

    private static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("usage: MergeTool <skeletonRoot> <recoveredRoot> [--apply] [--report <file>] [--label <name>]");
            return 2;
        }

        string skeletonRoot = Path.GetFullPath(args[0]);
        string recoveredRoot = Path.GetFullPath(args[1]);
        bool apply = args.Contains("--apply");
        string reportPath = null;
        string label = Path.GetFileName(skeletonRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        int ri = Array.IndexOf(args, "--report");
        if (ri >= 0 && ri + 1 < args.Length) reportPath = args[ri + 1];
        int li = Array.IndexOf(args, "--label");
        if (li >= 0 && li + 1 < args.Length) label = args[li + 1];

        if (args.Contains("--revert-failures"))
        {
            return RevertFailures(args);
        }

        if (args.Contains("--list-stubs"))
        {
            return ListStubs(args);
        }

        var skeletonFiles = Directory.EnumerateFiles(skeletonRoot, "*.cs", SearchOption.AllDirectories)
            .Where(p => !p.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar))
            .Where(p => Path.GetFileName(p) != "AssemblyInfo.cs")
            .ToList();
        var recoveredFiles = Directory.EnumerateFiles(recoveredRoot, "*.cs", SearchOption.AllDirectories)
            .Where(p => Path.GetFileName(p) != "AssemblyInfo.cs")
            .Where(p => Path.GetFileName(p) != "-PrivateImplementationDetails-.cs")
            .Where(p => p.IndexOf("Cpp2ILInjected", StringComparison.OrdinalIgnoreCase) < 0)
            .ToList();

        Console.WriteLine($"[{label}] skeleton files={skeletonFiles.Count} recovered files={recoveredFiles.Count}");

        var recoveredTypes = new Dictionary<string, List<TypeDeclarationSyntax>>();
        var recoveredFileByType = new Dictionary<string, string>();
        foreach (var file in recoveredFiles)
        {
            var root = CSharpSyntaxTree.ParseText(File.ReadAllText(file), path: file).GetRoot();
            foreach (var td in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var name = FullTypeName(td);
                if (name == null) continue;
                if (!recoveredTypes.TryGetValue(name, out var list))
                    recoveredTypes[name] = list = new List<TypeDeclarationSyntax>();
                list.Add(td);
                if (!recoveredFileByType.ContainsKey(name)) recoveredFileByType[name] = file;
            }
        }

        if (args.Contains("--add-usings"))
        {
            int usingFilesChanged = 0, usingsAdded = 0;
            foreach (var file in skeletonFiles)
            {
                var root = CSharpSyntaxTree.ParseText(File.ReadAllText(file), path: file).GetRoot();
                if (root is not CompilationUnitSyntax cu) continue;

                var recFiles = new HashSet<string>();
                foreach (var td in cu.DescendantNodes().OfType<TypeDeclarationSyntax>())
                {
                    var name = FullTypeName(td);
                    if (name != null && recoveredFileByType.TryGetValue(name, out var rf)) recFiles.Add(rf);
                }
                if (recFiles.Count == 0) continue;

                var existing = new HashSet<string>(cu.Usings.Select(UKey));
                var toAdd = new List<UsingDirectiveSyntax>();
                foreach (var rf in recFiles)
                {
                    var rroot = CSharpSyntaxTree.ParseText(File.ReadAllText(rf), path: rf).GetRoot();
                    if (rroot is not CompilationUnitSyntax rcu) continue;
                    foreach (var u in rcu.Usings)
                    {
                        var key = UKey(u);
                        if (key == "Cpp2ILInjected" || key.StartsWith("Cpp2ILInjected.")) continue;
                        if (existing.Add(key)) toAdd.Add(u.WithLeadingTrivia().WithTrailingTrivia());
                    }
                }
                if (toAdd.Count > 0)
                {
                    var updated = cu.AddUsings(toAdd.ToArray());
                    if (apply) File.WriteAllText(file, updated.ToFullString(), new UTF8Encoding(false));
                    usingFilesChanged++;
                    usingsAdded += toAdd.Count;
                }
            }
            Console.WriteLine($"[{label}] add-usings: filesChanged={usingFilesChanged} usingsAdded={usingsAdded}");
            return 0;
        }

        int filesChanged = 0, membersReplaced = 0, skippedBad = 0, unmatchedMembers = 0, typesMatched = 0, typesMissing = 0;
        var skipped = new List<string>();
        var unmatched = new List<string>();

        foreach (var file in skeletonFiles)
        {
            var root = CSharpSyntaxTree.ParseText(File.ReadAllText(file), path: file).GetRoot();
            var replacements = new Dictionary<SyntaxNode, SyntaxNode>();

            foreach (var skelType in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var fullName = FullTypeName(skelType);
                if (fullName == null) continue;
                if (!recoveredTypes.TryGetValue(fullName, out var recDecls))
                {
                    typesMissing++;
                    continue;
                }
                typesMatched++;

                var recMethods = new Dictionary<string, MemberDeclarationSyntax>();
                var recProps = new Dictionary<string, PropertyDeclarationSyntax>();
                var recIndexers = new Dictionary<string, IndexerDeclarationSyntax>();
                var recEvents = new Dictionary<string, EventDeclarationSyntax>();
                var recFields = new Dictionary<string, VariableDeclaratorSyntax>();

                foreach (var rtd in recDecls)
                {
                    foreach (var m in rtd.Members)
                    {
                        switch (m)
                        {
                            case MethodDeclarationSyntax md when md.Body != null || md.ExpressionBody != null:
                                recMethods[MethodKey(md)] = md;
                                break;
                            case ConstructorDeclarationSyntax cd when cd.Body != null:
                                recMethods[MethodKey(cd)] = cd;
                                break;
                            case DestructorDeclarationSyntax dd when dd.Body != null || dd.ExpressionBody != null:
                                recMethods[MethodKey(dd)] = dd;
                                break;
                            case OperatorDeclarationSyntax od when od.Body != null || od.ExpressionBody != null:
                                recMethods[MethodKey(od)] = od;
                                break;
                            case ConversionOperatorDeclarationSyntax cod when cod.Body != null || cod.ExpressionBody != null:
                                recMethods[MethodKey(cod)] = cod;
                                break;
                            case PropertyDeclarationSyntax pd:
                                recProps[PropertyKey(pd)] = pd;
                                break;
                            case IndexerDeclarationSyntax id:
                                recIndexers[IndexerKey(id)] = id;
                                break;
                            case EventDeclarationSyntax ed:
                                recEvents[EventKey(ed)] = ed;
                                break;
                            case FieldDeclarationSyntax fd:
                                foreach (var v in fd.Declaration.Variables)
                                    recFields[v.Identifier.Text] = v;
                                break;
                        }
                    }
                }

                foreach (var member in skelType.Members)
                {
                    switch (member)
                    {
                        case MethodDeclarationSyntax sm:
                            {
                                if (sm.Modifiers.Any(SyntaxKind.PartialKeyword)) break;
                                if (!recMethods.TryGetValue(MethodKey(sm), out var rm))
                                {
                                    if (sm.Body != null || sm.ExpressionBody != null) { unmatchedMembers++; unmatched.Add(fullName + " :: " + MethodKey(sm)); }
                                    break;
                                }
                                if (IsBadMethod(rm)) { skippedBad++; skipped.Add(fullName + " :: " + MethodKey(sm)); break; }
                                var updated = sm.WithBody(((MethodDeclarationSyntax)rm).Body)
                                                .WithExpressionBody(((MethodDeclarationSyntax)rm).ExpressionBody);
                                updated = updated.WithSemicolonToken(((MethodDeclarationSyntax)rm).ExpressionBody != null
                                    ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
                                replacements[sm] = updated;
                                membersReplaced++;
                                break;
                            }
                        case ConstructorDeclarationSyntax sc:
                            {
                                if (!recMethods.TryGetValue(MethodKey(sc), out var rm)) { unmatchedMembers++; unmatched.Add(fullName + " :: " + MethodKey(sc)); break; }
                                if (IsBadMethod(rm)) { skippedBad++; skipped.Add(fullName + " :: " + MethodKey(sc)); break; }
                                var rc = (ConstructorDeclarationSyntax)rm;
                                replacements[sc] = sc.WithInitializer(rc.Initializer).WithBody(rc.Body);
                                membersReplaced++;
                                break;
                            }
                        case DestructorDeclarationSyntax sd:
                            {
                                if (!recMethods.TryGetValue(MethodKey(sd), out var rm)) { unmatchedMembers++; unmatched.Add(fullName + " :: " + MethodKey(sd)); break; }
                                if (IsBadMethod(rm)) { skippedBad++; skipped.Add(fullName + " :: " + MethodKey(sd)); break; }
                                var rd = (DestructorDeclarationSyntax)rm;
                                var updated = sd.WithBody(rd.Body).WithExpressionBody(rd.ExpressionBody);
                                updated = updated.WithSemicolonToken(rd.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
                                replacements[sd] = updated;
                                membersReplaced++;
                                break;
                            }
                        case OperatorDeclarationSyntax so:
                            {
                                if (!recMethods.TryGetValue(MethodKey(so), out var rm)) { unmatchedMembers++; unmatched.Add(fullName + " :: " + MethodKey(so)); break; }
                                if (IsBadMethod(rm)) { skippedBad++; skipped.Add(fullName + " :: " + MethodKey(so)); break; }
                                var ro = (OperatorDeclarationSyntax)rm;
                                var updated = so.WithBody(ro.Body).WithExpressionBody(ro.ExpressionBody);
                                updated = updated.WithSemicolonToken(ro.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
                                replacements[so] = updated;
                                membersReplaced++;
                                break;
                            }
                        case ConversionOperatorDeclarationSyntax sco:
                            {
                                if (!recMethods.TryGetValue(MethodKey(sco), out var rm)) { unmatchedMembers++; unmatched.Add(fullName + " :: " + MethodKey(sco)); break; }
                                if (IsBadMethod(rm)) { skippedBad++; skipped.Add(fullName + " :: " + MethodKey(sco)); break; }
                                var rco = (ConversionOperatorDeclarationSyntax)rm;
                                var updated = sco.WithBody(rco.Body).WithExpressionBody(rco.ExpressionBody);
                                updated = updated.WithSemicolonToken(rco.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
                                replacements[sco] = updated;
                                membersReplaced++;
                                break;
                            }
                        case PropertyDeclarationSyntax sp:
                            MergeProperty(sp, recProps, replacements, ref membersReplaced, ref skippedBad, ref unmatchedMembers, skipped, unmatched, fullName);
                            break;
                        case IndexerDeclarationSyntax si:
                            MergeIndexer(si, recIndexers, replacements, ref membersReplaced, ref skippedBad, ref unmatchedMembers, skipped, unmatched, fullName);
                            break;
                        case EventDeclarationSyntax se:
                            MergeEvent(se, recEvents, replacements, ref membersReplaced, ref skippedBad, ref unmatchedMembers, skipped, unmatched, fullName);
                            break;
                        case FieldDeclarationSyntax sf:
                            {
                                foreach (var v in sf.Declaration.Variables)
                                {
                                    if (!recFields.TryGetValue(v.Identifier.Text, out var rv) || rv.Initializer == null) continue;
                                    if (IsBadNode(rv.Initializer.Value)) continue;
                                    if (v.Initializer != null && v.Initializer.IsEquivalentTo(rv.Initializer)) continue;
                                    replacements[v] = v.WithInitializer(rv.Initializer);
                                    membersReplaced++;
                                }
                                break;
                            }
                    }
                }
            }

            if (replacements.Count > 0)
            {
                var newRoot = root.ReplaceNodes(replacements.Keys, (oldNode, _) => replacements[oldNode]);
                if (apply)
                    File.WriteAllText(file, newRoot.ToFullString(), new UTF8Encoding(false));
                filesChanged++;
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine($"label: {label}");
        sb.AppendLine($"skeleton files: {skeletonFiles.Count}");
        sb.AppendLine($"recovered files: {recoveredFiles.Count}");
        sb.AppendLine($"files changed: {filesChanged}");
        sb.AppendLine($"types matched: {typesMatched}");
        sb.AppendLine($"types missing in recovered: {typesMissing}");
        sb.AppendLine($"members replaced: {membersReplaced}");
        sb.AppendLine($"members skipped (bad body): {skippedBad}");
        sb.AppendLine($"members unmatched: {unmatchedMembers}");
        sb.AppendLine();
        sb.AppendLine("=== SKIPPED (bad body) ===");
        foreach (var s in skipped.Take(20000)) sb.AppendLine(s);
        sb.AppendLine();
        sb.AppendLine("=== UNMATCHED ===");
        foreach (var s in unmatched.Take(20000)) sb.AppendLine(s);

        var summary = $"[{label}] filesChanged={filesChanged} typesMatched={typesMatched} typesMissing={typesMissing} membersReplaced={membersReplaced} skippedBad={skippedBad} unmatched={unmatchedMembers}";
        Console.WriteLine(summary);

        if (reportPath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(reportPath)));
            File.WriteAllText(reportPath, sb.ToString(), new UTF8Encoding(false));
            File.AppendAllText(reportPath, Environment.NewLine + "SUMMARY: " + summary + Environment.NewLine);
        }
        return 0;
    }

    private static int RevertFailures(string[] args)
    {
        string Arg(string name)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        string projectRoot = Arg("--project");
        string logPath = Arg("--log");
        string currentRoot = Arg("--current-root");
        string stubRoot = Arg("--stub-root");
        bool apply = args.Contains("--apply");
        if (projectRoot == null || logPath == null || currentRoot == null || stubRoot == null)
        {
            Console.WriteLine("revert usage: --revert-failures --project <root> --log <unity.log> --current-root <dir> --stub-root <dir> [--apply]");
            return 2;
        }

        var byFile = new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);
        var re = new Regex(@"^(?<file>Assets\\[^\(]+?)\((?<line>\d+),\d+\):\s*error\s+CS\d+", RegexOptions.Compiled);
        foreach (var raw in File.ReadAllLines(logPath))
        {
            var m = re.Match(raw.Trim());
            if (!m.Success) continue;
            var file = m.Groups["file"].Value;
            int line = int.Parse(m.Groups["line"].Value) - 1;
            if (!byFile.TryGetValue(file, out var set)) byFile[file] = set = new HashSet<int>();
            set.Add(line);
        }

        int filesChanged = 0, membersReverted = 0, unresolved = 0;
        foreach (var kv in byFile)
        {
            var currentFile = Path.Combine(projectRoot, kv.Key);
            if (!File.Exists(currentFile)) { unresolved++; continue; }
            var rel = Path.GetRelativePath(currentRoot, currentFile);
            var stubFile = Path.Combine(stubRoot, rel);
            if (!File.Exists(stubFile))
            {
                var cand = Directory.EnumerateFiles(stubRoot, Path.GetFileName(currentFile), SearchOption.AllDirectories).FirstOrDefault();
                if (cand == null) { unresolved++; continue; }
                stubFile = cand;
            }

            var currentRootNode = CSharpSyntaxTree.ParseText(File.ReadAllText(currentFile), path: currentFile).GetRoot();
            var stubRootNode = CSharpSyntaxTree.ParseText(File.ReadAllText(stubFile), path: stubFile).GetRoot();

            var stubIndex = new Dictionary<string, Dictionary<string, MemberDeclarationSyntax>>();
            var stubFieldIndex = new Dictionary<string, Dictionary<string, VariableDeclaratorSyntax>>();
            foreach (var td in stubRootNode.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var fn = FullTypeName(td);
                if (fn == null) continue;
                if (!stubIndex.TryGetValue(fn, out var map)) stubIndex[fn] = map = new Dictionary<string, MemberDeclarationSyntax>();
                if (!stubFieldIndex.TryGetValue(fn, out var fmap)) stubFieldIndex[fn] = fmap = new Dictionary<string, VariableDeclaratorSyntax>();
                foreach (var m in td.Members)
                {
                    var key = KeyOf(m);
                    if (key != null) map[key] = m;
                    if (m is FieldDeclarationSyntax fd)
                        foreach (var v in fd.Declaration.Variables) fmap[v.Identifier.Text] = v;
                }
            }

            var replacements = new Dictionary<SyntaxNode, SyntaxNode>();
            foreach (var td in currentRootNode.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var fn = FullTypeName(td);
                if (fn == null || !stubIndex.TryGetValue(fn, out var map)) continue;

                foreach (var m in td.Members)
                {
                    var span = m.GetLocation().GetLineSpan();
                    bool hit = false;
                    for (int l = span.StartLinePosition.Line; l <= span.EndLinePosition.Line; l++)
                        if (kv.Value.Contains(l)) { hit = true; break; }
                    if (!hit) continue;

                    if (m is FieldDeclarationSyntax fd)
                    {
                        if (!stubFieldIndex.TryGetValue(fn, out var fmap)) continue;
                        foreach (var v in fd.Declaration.Variables)
                        {
                            if (fmap.TryGetValue(v.Identifier.Text, out var sv))
                            {
                                replacements[v] = v.WithInitializer(sv.Initializer);
                                membersReverted++;
                            }
                        }
                        continue;
                    }

                    var key2 = KeyOf(m);
                    if (key2 == null || !map.TryGetValue(key2, out var stubMember)) { unresolved++; continue; }
                    var reverted = RevertMember(m, stubMember);
                    if (reverted != null) { replacements[m] = reverted; membersReverted++; }
                    else unresolved++;
                }
            }

            if (replacements.Count > 0)
            {
                var newRoot = currentRootNode.ReplaceNodes(replacements.Keys, (oldNode, _) => replacements[oldNode]);
                if (apply) File.WriteAllText(currentFile, newRoot.ToFullString(), new UTF8Encoding(false));
                filesChanged++;
            }
        }

        Console.WriteLine($"revert-failures: files={byFile.Count} filesChanged={filesChanged} membersReverted={membersReverted} unresolved={unresolved}");
        return 0;
    }

    private static int ListStubs(string[] args)
    {
        string Arg(string name)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        string currentRoot = Arg("--current-root");
        string stubRoot = Arg("--stub-root");
        string outPath = Arg("--out");
        string label = Arg("--label") ?? "stubs";
        if (currentRoot == null || stubRoot == null)
        {
            Console.WriteLine("list-stubs usage: --list-stubs --current-root <dir> --stub-root <dir> --out <tsv> [--label x]");
            return 2;
        }

        var rows = new List<string> { "file\ttype\tkind\tmember" };
        var perFile = new Dictionary<string, int>();
        int total = 0;
        foreach (var currentFile in Directory.EnumerateFiles(currentRoot, "*.cs", SearchOption.AllDirectories))
        {
            var rel = Path.GetRelativePath(currentRoot, currentFile);
            var stubFile = Path.Combine(stubRoot, rel);
            if (!File.Exists(stubFile)) continue;

            var curRoot = CSharpSyntaxTree.ParseText(File.ReadAllText(currentFile), path: currentFile).GetRoot();
            var stubRootNode = CSharpSyntaxTree.ParseText(File.ReadAllText(stubFile), path: stubFile).GetRoot();

            var stubIndex = new Dictionary<string, Dictionary<string, MemberDeclarationSyntax>>();
            foreach (var td in stubRootNode.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var fn = FullTypeName(td);
                if (fn == null) continue;
                if (!stubIndex.TryGetValue(fn, out var map)) stubIndex[fn] = map = new Dictionary<string, MemberDeclarationSyntax>();
                foreach (var m in td.Members)
                {
                    var key = KeyOf(m);
                    if (key != null) map[key] = m;
                }
            }

            foreach (var td in curRoot.DescendantNodes().OfType<TypeDeclarationSyntax>())
            {
                var fn = FullTypeName(td);
                if (fn == null || !stubIndex.TryGetValue(fn, out var map)) continue;
                foreach (var m in td.Members)
                {
                    var key = KeyOf(m);
                    if (key == null) continue;
                    if (!map.TryGetValue(key, out var stubMember)) continue;
                    if (!BodiesEqual(m, stubMember)) continue;
                    var kindName = m.Kind().ToString().Replace("Declaration", "");
                    rows.Add(rel.Replace('\\', '/') + "\t" + fn + "\t" + kindName + "\t" + key);
                    perFile[rel] = perFile.TryGetValue(rel, out var c) ? c + 1 : 1;
                    total++;
                }
            }
        }

        if (outPath != null) File.WriteAllLines(outPath, rows, new UTF8Encoding(false));
        Console.WriteLine($"[{label}] stub members={total} files={perFile.Count}");
        foreach (var kv in perFile.OrderByDescending(k => k.Value).Take(30))
            Console.WriteLine($"  {kv.Value,4}  {kv.Key}");
        return 0;
    }

    private static bool BodiesEqual(MemberDeclarationSyntax cur, MemberDeclarationSyntax stub)
    {
        switch (cur)
        {
            case MethodDeclarationSyntax cm when stub is MethodDeclarationSyntax sm:
                return Eq(cm.Body, sm.Body) && Eq(cm.ExpressionBody, sm.ExpressionBody);
            case ConstructorDeclarationSyntax cc when stub is ConstructorDeclarationSyntax sc:
                return Eq(cc.Body, sc.Body);
            case DestructorDeclarationSyntax cd when stub is DestructorDeclarationSyntax sd:
                return Eq(cd.Body, sd.Body) && Eq(cd.ExpressionBody, sd.ExpressionBody);
            case OperatorDeclarationSyntax co when stub is OperatorDeclarationSyntax so:
                return Eq(co.Body, so.Body) && Eq(co.ExpressionBody, so.ExpressionBody);
            case ConversionOperatorDeclarationSyntax cco when stub is ConversionOperatorDeclarationSyntax sco:
                return Eq(cco.Body, sco.Body) && Eq(cco.ExpressionBody, sco.ExpressionBody);
            case PropertyDeclarationSyntax cp when stub is PropertyDeclarationSyntax sp:
                return AccessorsEqual(cp.AccessorList, sp.AccessorList) && Eq(cp.ExpressionBody, sp.ExpressionBody);
            case IndexerDeclarationSyntax ci when stub is IndexerDeclarationSyntax si:
                return AccessorsEqual(ci.AccessorList, si.AccessorList) && Eq(ci.ExpressionBody, si.ExpressionBody);
            case EventDeclarationSyntax ce when stub is EventDeclarationSyntax se:
                return AccessorsEqual(ce.AccessorList, se.AccessorList);
            default:
                return false;
        }
    }

    private static bool Eq(SyntaxNode a, SyntaxNode b)
        => (a == null && b == null) || (a != null && b != null && a.ToString() == b.ToString());

    private static bool AccessorsEqual(AccessorListSyntax a, AccessorListSyntax b)
    {
        if (a == null || b == null) return a == null && b == null;
        if (a.Accessors.Count != b.Accessors.Count) return false;
        for (int i = 0; i < a.Accessors.Count; i++)
        {
            var x = a.Accessors[i];
            var y = b.Accessors[i];
            if (x.Keyword.Text != y.Keyword.Text) return false;
            if (!Eq(x.Body, y.Body) || !Eq(x.ExpressionBody, y.ExpressionBody)) return false;
        }
        return true;
    }

    private static string KeyOf(MemberDeclarationSyntax m)
    {
        switch (m)
        {
            case MethodDeclarationSyntax md: return MethodKey(md);
            case ConstructorDeclarationSyntax cd: return MethodKey(cd);
            case DestructorDeclarationSyntax dd: return MethodKey(dd);
            case OperatorDeclarationSyntax od: return MethodKey(od);
            case ConversionOperatorDeclarationSyntax cod: return MethodKey(cod);
            case PropertyDeclarationSyntax pd: return PropertyKey(pd);
            case IndexerDeclarationSyntax id: return IndexerKey(id);
            case EventDeclarationSyntax ed: return EventKey(ed);
            default: return null;
        }
    }

    private static MemberDeclarationSyntax RevertMember(MemberDeclarationSyntax cur, MemberDeclarationSyntax stub)
    {
        switch (cur)
        {
            case MethodDeclarationSyntax cm when stub is MethodDeclarationSyntax sm:
                return cm.WithBody(sm.Body).WithExpressionBody(sm.ExpressionBody)
                         .WithSemicolonToken(sm.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            case ConstructorDeclarationSyntax cc when stub is ConstructorDeclarationSyntax sc:
                return cc.WithInitializer(sc.Initializer).WithBody(sc.Body);
            case DestructorDeclarationSyntax cd when stub is DestructorDeclarationSyntax sd:
                return cd.WithBody(sd.Body).WithExpressionBody(sd.ExpressionBody)
                         .WithSemicolonToken(sd.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            case OperatorDeclarationSyntax co when stub is OperatorDeclarationSyntax so:
                return co.WithBody(so.Body).WithExpressionBody(so.ExpressionBody)
                         .WithSemicolonToken(so.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            case ConversionOperatorDeclarationSyntax cco when stub is ConversionOperatorDeclarationSyntax sco:
                return cco.WithBody(sco.Body).WithExpressionBody(sco.ExpressionBody)
                          .WithSemicolonToken(sco.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            case PropertyDeclarationSyntax cp when stub is PropertyDeclarationSyntax sp:
                return cp.WithAccessorList(sp.AccessorList).WithExpressionBody(sp.ExpressionBody)
                         .WithSemicolonToken(sp.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            case IndexerDeclarationSyntax ci when stub is IndexerDeclarationSyntax si:
                return ci.WithAccessorList(si.AccessorList).WithExpressionBody(si.ExpressionBody)
                         .WithSemicolonToken(si.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            case EventDeclarationSyntax ce when stub is EventDeclarationSyntax se:
                return ce.WithAccessorList(se.AccessorList);
            default:
                return null;
        }
    }

    private static void MergeProperty(
        PropertyDeclarationSyntax sp,
        Dictionary<string, PropertyDeclarationSyntax> recProps,
        Dictionary<SyntaxNode, SyntaxNode> replacements,
        ref int membersReplaced, ref int skippedBad, ref int unmatchedMembers,
        List<string> skipped, List<string> unmatched, string fullName)
    {
        if (!recProps.TryGetValue(PropertyKey(sp), out var rp))
        {
            unmatchedMembers++;
            unmatched.Add(fullName + " :: " + PropertyKey(sp));
            return;
        }

        if (sp.AccessorList == null)
        {
            if (rp.AccessorList != null)
            {
                var accessors = rp.AccessorList.Accessors;
                if (accessors.Any(a => IsBadNode(a)) || IsMixedAccessorList(rp.AccessorList))
                {
                    skippedBad++;
                    skipped.Add(fullName + " :: " + PropertyKey(sp));
                    return;
                }
                replacements[sp] = sp.WithAccessorList(StripAttributes(rp.AccessorList)).WithExpressionBody(null).WithSemicolonToken(default);
                membersReplaced++;
            }
            else if (rp.ExpressionBody != null)
            {
                if (IsBadNode(rp.ExpressionBody))
                {
                    skippedBad++;
                    skipped.Add(fullName + " :: " + PropertyKey(sp));
                    return;
                }
                replacements[sp] = sp.WithExpressionBody(rp.ExpressionBody);
                membersReplaced++;
            }
            return;
        }

        var newAccessors = new List<AccessorDeclarationSyntax>();
        bool any = false;
        foreach (var acc in sp.AccessorList.Accessors)
        {
            var racc = rp.AccessorList?.Accessors.FirstOrDefault(a => a.Keyword.Text == acc.Keyword.Text);
            if (racc == null || (racc.Body == null && racc.ExpressionBody == null))
            {
                newAccessors.Add(acc);
                continue;
            }
            if (IsBadNode(racc))
            {
                skippedBad++;
                skipped.Add(fullName + " :: " + PropertyKey(sp) + "::" + acc.Keyword.Text);
                newAccessors.Add(acc);
                continue;
            }
            var updated = acc.WithBody(racc.Body).WithExpressionBody(racc.ExpressionBody)
                             .WithSemicolonToken(racc.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            newAccessors.Add(updated);
            any = true;
            membersReplaced++;
        }
        var mergedList = SyntaxFactory.AccessorList(SyntaxFactory.List(newAccessors));
        if (any)
        {
            if (IsMixedAccessorList(mergedList))
            {
                skippedBad++;
                skipped.Add(fullName + " :: " + PropertyKey(sp) + " (mixed auto)");
            }
            else
            {
                replacements[sp] = sp.WithAccessorList(mergedList);
            }
        }
    }

    private static void MergeIndexer(
        IndexerDeclarationSyntax si,
        Dictionary<string, IndexerDeclarationSyntax> recIndexers,
        Dictionary<SyntaxNode, SyntaxNode> replacements,
        ref int membersReplaced, ref int skippedBad, ref int unmatchedMembers,
        List<string> skipped, List<string> unmatched, string fullName)
    {
        if (!recIndexers.TryGetValue(IndexerKey(si), out var ri))
        {
            unmatchedMembers++;
            unmatched.Add(fullName + " :: " + IndexerKey(si));
            return;
        }

        if (si.AccessorList == null)
        {
            if (ri.AccessorList != null)
            {
                if (ri.AccessorList.Accessors.Any(a => IsBadNode(a)) || IsMixedAccessorList(ri.AccessorList)) { skippedBad++; skipped.Add(fullName + " :: " + IndexerKey(si)); return; }
                replacements[si] = si.WithAccessorList(StripAttributes(ri.AccessorList)).WithExpressionBody(null).WithSemicolonToken(default);
                membersReplaced++;
            }
            else if (ri.ExpressionBody != null)
            {
                if (IsBadNode(ri.ExpressionBody)) { skippedBad++; skipped.Add(fullName + " :: " + IndexerKey(si)); return; }
                replacements[si] = si.WithExpressionBody(ri.ExpressionBody);
                membersReplaced++;
            }
            return;
        }

        var newAccessors = new List<AccessorDeclarationSyntax>();
        bool any = false;
        foreach (var acc in si.AccessorList.Accessors)
        {
            var racc = ri.AccessorList?.Accessors.FirstOrDefault(a => a.Keyword.Text == acc.Keyword.Text);
            if (racc == null || (racc.Body == null && racc.ExpressionBody == null)) { newAccessors.Add(acc); continue; }
            if (IsBadNode(racc)) { skippedBad++; skipped.Add(fullName + " :: " + IndexerKey(si) + "::" + acc.Keyword.Text); newAccessors.Add(acc); continue; }
            var updated = acc.WithBody(racc.Body).WithExpressionBody(racc.ExpressionBody)
                             .WithSemicolonToken(racc.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            newAccessors.Add(updated);
            any = true;
            membersReplaced++;
        }
        var mergedList = SyntaxFactory.AccessorList(SyntaxFactory.List(newAccessors));
        if (any)
        {
            if (IsMixedAccessorList(mergedList))
            {
                skippedBad++;
                skipped.Add(fullName + " :: " + IndexerKey(si) + " (mixed auto)");
            }
            else
            {
                replacements[si] = si.WithAccessorList(mergedList);
            }
        }
    }

    private static void MergeEvent(
        EventDeclarationSyntax se,
        Dictionary<string, EventDeclarationSyntax> recEvents,
        Dictionary<SyntaxNode, SyntaxNode> replacements,
        ref int membersReplaced, ref int skippedBad, ref int unmatchedMembers,
        List<string> skipped, List<string> unmatched, string fullName)
    {
        if (!recEvents.TryGetValue(EventKey(se), out var re))
        {
            unmatchedMembers++;
            unmatched.Add(fullName + " :: " + EventKey(se));
            return;
        }

        if (se.AccessorList == null)
        {
            if (re.AccessorList != null)
            {
                if (re.AccessorList.Accessors.Any(a => IsBadNode(a)) || IsMixedAccessorList(re.AccessorList)) { skippedBad++; skipped.Add(fullName + " :: " + EventKey(se)); return; }
                replacements[se] = se.WithAccessorList(StripAttributes(re.AccessorList));
                membersReplaced++;
            }
            return;
        }

        var newAccessors = new List<AccessorDeclarationSyntax>();
        bool any = false;
        foreach (var acc in se.AccessorList.Accessors)
        {
            var racc = re.AccessorList?.Accessors.FirstOrDefault(a => a.Keyword.Text == acc.Keyword.Text);
            if (racc == null || (racc.Body == null && racc.ExpressionBody == null)) { newAccessors.Add(acc); continue; }
            if (IsBadNode(racc)) { skippedBad++; skipped.Add(fullName + " :: " + EventKey(se) + "::" + acc.Keyword.Text); newAccessors.Add(acc); continue; }
            var updated = acc.WithBody(racc.Body).WithExpressionBody(racc.ExpressionBody)
                             .WithSemicolonToken(racc.ExpressionBody != null ? SyntaxFactory.Token(SyntaxKind.SemicolonToken) : default);
            newAccessors.Add(updated);
            any = true;
            membersReplaced++;
        }
        var mergedList = SyntaxFactory.AccessorList(SyntaxFactory.List(newAccessors));
        if (any)
        {
            if (IsMixedAccessorList(mergedList))
            {
                skippedBad++;
                skipped.Add(fullName + " :: " + EventKey(se) + " (mixed auto)");
            }
            else
            {
                replacements[se] = se.WithAccessorList(mergedList);
            }
        }
    }

    private static bool IsBadMethod(MemberDeclarationSyntax m)
    {
        if (m is MethodDeclarationSyntax md)
            return (md.Body != null && IsBadNode(md.Body)) || (md.ExpressionBody != null && IsBadNode(md.ExpressionBody));
        if (m is ConstructorDeclarationSyntax cd)
            return cd.Body != null && IsBadNode(cd.Body);
        if (m is DestructorDeclarationSyntax dd)
            return (dd.Body != null && IsBadNode(dd.Body)) || (dd.ExpressionBody != null && IsBadNode(dd.ExpressionBody));
        if (m is OperatorDeclarationSyntax od)
            return (od.Body != null && IsBadNode(od.Body)) || (od.ExpressionBody != null && IsBadNode(od.ExpressionBody));
        if (m is ConversionOperatorDeclarationSyntax cod)
            return (cod.Body != null && IsBadNode(cod.Body)) || (cod.ExpressionBody != null && IsBadNode(cod.ExpressionBody));
        return true;
    }

    private static bool IsBadNode(SyntaxNode node) => node != null && BadBody.IsMatch(node.ToString());

    private static bool IsMixedAccessorList(AccessorListSyntax list)
    {
        if (list == null) return false;
        bool hasBody = list.Accessors.Any(a => a.Body != null || a.ExpressionBody != null);
        bool hasAuto = list.Accessors.Any(a => a.Body == null && a.ExpressionBody == null);
        return hasBody && hasAuto;
    }

    private static AccessorListSyntax StripAttributes(AccessorListSyntax list)
    {
        if (list == null) return null;
        return list.WithAccessors(SyntaxFactory.List(
            list.Accessors.Select(a => a.WithAttributeLists(SyntaxFactory.List<AttributeListSyntax>()))));
    }

    private static string MethodKey(MemberDeclarationSyntax m)
    {
        switch (m)
        {
            case MethodDeclarationSyntax md:
                return "M|" + (md.ExplicitInterfaceSpecifier?.ToString() ?? "") + "|" + md.Identifier.Text + "|" +
                       (md.TypeParameterList?.Parameters.Count ?? 0) + "|" + Params(md.ParameterList);
            case ConstructorDeclarationSyntax cd:
                return "C|" + Params(cd.ParameterList);
            case DestructorDeclarationSyntax _:
                return "D|";
            case OperatorDeclarationSyntax od:
                return "O|" + od.OperatorToken.Text + "|" + Params(od.ParameterList);
            case ConversionOperatorDeclarationSyntax cod:
                return "OC|" + Normalize(cod.Type) + "|" + Params(cod.ParameterList);
            default:
                return "X|" + m.Kind() + "|" + m;
        }
    }

    private static string PropertyKey(PropertyDeclarationSyntax p) =>
        "P|" + (p.ExplicitInterfaceSpecifier?.ToString() ?? "") + "|" + p.Identifier.Text;

    private static string IndexerKey(IndexerDeclarationSyntax i) =>
        "I|" + Params(i.ParameterList);

    private static string EventKey(EventDeclarationSyntax e) =>
        "E|" + (e.ExplicitInterfaceSpecifier?.ToString() ?? "") + "|" + e.Identifier.Text;

    private static string NormTypeParam(TypeParameterListSyntax t) =>
        t == null ? "0" : t.Parameters.Count.ToString();

    private static string Params(BaseParameterListSyntax pl)
    {
        if (pl == null) return "";
        return string.Join(",", pl.Parameters.Select(p =>
            string.Join(" ", p.Modifiers.Select(t => t.Text)) + "|" + Normalize(p.Type) + "|" + (p.Default != null ? "def" : "")));
    }

    private static string Normalize(TypeSyntax t) =>
        t == null ? "" : Regex.Replace(t.ToString(), "\\s+", "");

    private static string UKey(UsingDirectiveSyntax u)
    {
        var stat = u.StaticKeyword.IsKind(SyntaxKind.StaticKeyword) ? "static " : "";
        var alias = u.Alias != null ? u.Alias.Name.ToString() + "=" : "";
        return stat + alias + (u.Name?.ToString() ?? "");
    }

    private static string FullTypeName(TypeDeclarationSyntax td)
    {
        var typeNames = new List<string>();
        for (SyntaxNode n = td; n is TypeDeclarationSyntax t; n = n.Parent)
            typeNames.Insert(0, t.Identifier.Text + (t.TypeParameterList != null ? "`" + t.TypeParameterList.Parameters.Count : ""));

        string ns = null;
        for (var n = td.Parent; n != null; n = n.Parent)
        {
            if (n is BaseNamespaceDeclarationSyntax bns)
            {
                ns = bns.Name.ToString();
                break;
            }
        }
        var full = string.Join(".", typeNames);
        return ns == null ? full : ns + "." + full;
    }
}
