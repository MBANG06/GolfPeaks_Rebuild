// Resolve Il2CppClass* stored at given pointer variables and print name/namespace.
//@category GolfPeaks
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;

public class ReadClassName extends GhidraScript {
    private String readCStr(long ptr) {
        if (ptr == 0) return "<null>";
        Address a = toAddr(ptr);
        StringBuilder sb = new StringBuilder();
        try {
            for (int i = 0; i < 256; i++) {
                byte b = getByte(a.add(i));
                if (b == 0) break;
                sb.append((char) (b & 0xFF));
            }
        } catch (Exception e) {
            return "<err:" + e.getMessage() + ">";
        }
        return sb.toString();
    }

    @Override
    public void run() throws Exception {
        for (String s : getScriptArgs()) {
            long v = Long.decode(s);
            Address a = toAddr(v);
            long p = getLong(a);
            long namePtr = getLong(toAddr(p + 0x10));
            long nsPtr = getLong(toAddr(p + 0x18));
            println(String.format("%s -> class=0x%X name=%s ns=%s", s, p, readCStr(namePtr), readCStr(nsPtr)));
        }
    }
}
