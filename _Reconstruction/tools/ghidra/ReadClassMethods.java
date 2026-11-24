// Print method pointers of Il2CppClass* stored at given pointer variable addresses.
//@category GolfPeaks
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;

public class ReadClassMethods extends GhidraScript {
    @Override
    public void run() throws Exception {
        for (String s : getScriptArgs()) {
            long v = Long.decode(s);
            long klass = getLong(toAddr(v));
            long methods = getLong(toAddr(klass + 0x98));
            int count = (int) (getShort(toAddr(klass + 0x11C)) & 0xFFFF);
            println(String.format("CLASS %s -> 0x%X methods=0x%X count=%d", s, klass, methods, count));
            int n = Math.min(count, 40);
            for (int i = 0; i < n; i++) {
                long m = getLong(toAddr(methods + (long) i * 8));
                long fp = 0;
                try { fp = getLong(toAddr(m)); } catch (Exception e) { }
                println(String.format("  [%d] method=0x%X ptr=0x%X", i, m, fp));
            }
        }
    }
}
