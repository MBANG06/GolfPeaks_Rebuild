import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.util.task.ConsoleTaskMonitor;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.PrintWriter;

public class DumpDecomp extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 2) {
            println("usage: DumpDecomp.java <list.tsv> <outDir>");
            return;
        }
        String listPath = args[0];
        String outDirPath = args[1];
        File outDir = new File(outDirPath);
        outDir.mkdirs();

        FunctionManager fm = currentProgram.getFunctionManager();
        DecompInterface dec = new DecompInterface();
        dec.toggleCCode(true);
        dec.toggleSyntaxTree(false);
        dec.openProgram(currentProgram);
        ConsoleTaskMonitor mon = new ConsoleTaskMonitor();
        long base = currentProgram.getImageBase().getOffset();

        int n = 0, miss = 0, failed = 0;
        try (BufferedReader r = new BufferedReader(new InputStreamReader(new FileInputStream(listPath), "UTF-8"))) {
            String line;
            while ((line = r.readLine()) != null) {
                line = line.trim();
                if (line.isEmpty() || line.startsWith("#")) continue;
                String[] p = line.split("\t");
                long rva;
                try {
                    rva = Long.parseLong(p[0], 16);
                } catch (NumberFormatException e) {
                    continue;
                }
                String name = p.length > 1 ? p[1] : String.format("%X", rva);

                Function f = null;
                long target = (base != 0) ? base + rva : rva;
                Address a = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(target);
                if (a != null) f = fm.getFunctionAt(a);
                if (f == null && a != null) f = fm.getFunctionContaining(a);
                if (f == null && base != 0) {
                    Address b = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(rva);
                    if (b != null) f = fm.getFunctionAt(b);
                    if (f == null && b != null) f = fm.getFunctionContaining(b);
                }
                if (f == null) {
                    miss++;
                    continue;
                }

                String c;
                DecompileResults res = dec.decompileFunction(f, 90, mon);
                if (res != null && res.decompileCompleted()) {
                    c = res.getDecompiledFunction().getC();
                } else {
                    c = "// decompile failed: " + (res != null ? res.getErrorMessage() : "null");
                    failed++;
                }

                String safe = name.replaceAll("[^A-Za-z0-9_.-]", "_");
                File fout = new File(outDir, String.format("%X_%s.c", rva, safe));
                try (PrintWriter w = new PrintWriter(new OutputStreamWriter(new FileOutputStream(fout), "UTF-8"))) {
                    w.print(c);
                }
                n++;
            }
        }
        println("dumped=" + n + " missing=" + miss + " failed=" + failed);
    }
}
