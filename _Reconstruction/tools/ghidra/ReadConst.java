// Read constants at given addresses and print int/float/hex.
// Usage: ReadConst.java <addr1> <addr2> ...
//@category GolfPeaks
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;

public class ReadConst extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length == 0) {
            println("usage: ReadConst.java <addr> [addr...]");
            return;
        }
        for (String s : args) {
            long v = Long.decode(s);
            Address a = toAddr(v);
            try {
                int i = getInt(a);
                float f = getFloat(a);
                long q = getLong(a);
                println(String.format("%s  int=%d  0x%08X  float=%.9g  long=0x%016X", s, i, i, f, q));
            } catch (Exception e) {
                println(s + "  ERROR " + e.getMessage());
            }
        }
    }
}
