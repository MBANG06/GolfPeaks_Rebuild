import re
import sys

dump_path = sys.argv[1]
out_path = sys.argv[2]
selected = set(sys.argv[3:])

type_re = re.compile(
    r"^(?:public |private |protected |internal |sealed |abstract |static |readonly |partial )*"
    r"(?:class|struct|interface|enum) ([^\s:]+)"
)
rva_re = re.compile(r"//\s*RVA:\s*0x([0-9A-Fa-f]+)")
name_re = re.compile(r"\b([A-Za-z_][A-Za-z0-9_]*)\s*\(")

rows = []
cur_type = None
cur_selected = False
pending_rva = None

with open(dump_path, encoding="utf-8", errors="replace") as fh:
    for raw in fh:
        line = raw.rstrip("\n")
        stripped = line.strip()

        if line and line[0] not in " \t":
            m = type_re.match(stripped)
            if m:
                cur_type = m.group(1)
                cur_selected = any(
                    cur_type == s or cur_type.startswith(s + ".") for s in selected
                )
                pending_rva = None
            continue

        if not cur_selected or cur_type is None:
            continue

        m = rva_re.search(stripped)
        if m:
            pending_rva = int(m.group(1), 16)
            continue

        if pending_rva is None:
            continue
        if not stripped or stripped.startswith("//") or stripped.startswith("["):
            continue
        if "(" not in stripped:
            continue

        nm = name_re.search(stripped)
        if not nm:
            pending_rva = None
            continue

        rows.append((pending_rva, cur_type, nm.group(1), stripped))
        pending_rva = None

seen = set()
with open(out_path, "w", encoding="utf-8", newline="\n") as out:
    out.write("# rva\tname\tsignature\n")
    for rva, typ, name, sig in rows:
        key = (rva, typ, name)
        if key in seen:
            continue
        seen.add(key)
        sig = sig.replace("\t", " ")
        out.write("%X\t%s$$%s\t%s\n" % (rva, typ, name, sig))

print("types=%d methods=%d" % (len(selected), len(seen)))
