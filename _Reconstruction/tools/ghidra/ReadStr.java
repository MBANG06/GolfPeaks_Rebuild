// Read managed System.String literals referenced by pointer variables.
// Usage: ReadStr.java <ptr_addr1> <ptr_addr2> ...
//@category GolfPeaks
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;

public class ReadStr extends GhidraScript {
    @Override
    public void run() throws Exception {
        for (String s : getScriptArgs()) {
            long v = Long.decode(s);
            try {
                long strPtr = getLong(toAddr(v));
                if (strPtr == 0) {
                    println(s + " -> <null>");
                    continue;
                }
                int len = getInt(toAddr(strPtr + 0x10));
                Address chars = toAddr(strPtr + 0x14);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < len && i < 512; i++) {
                    sb.append((char) getShort(chars.add(i * 2)));
                }
                println(s + " -> len=" + len + " str=[" + sb + "]");
            } catch (Exception e) {
                println(s + " -> ERROR " + e.getMessage());
            }
        }
    }
}
