//@category GolfPeaks
import ghidra.app.script.GhidraScript;
import ghidra.program.model.mem.MemoryBlock;

public class Probe extends GhidraScript {
    @Override
    public void run() throws Exception {
        println("imageBase=" + currentProgram.getImageBase());
        for (String s : getScriptArgs()) {
            long v = Long.decode(s);
            var a = toAddr(v);
            MemoryBlock b = currentProgram.getMemory().getBlock(a);
            println(String.format("addr=0x%X block=%s start=0x%X end=0x%X", v,
                b == null ? "null" : b.getName(),
                b == null ? 0 : b.getStart().getOffset(),
                b == null ? 0 : b.getEnd().getOffset()));
            try {
                println(String.format("  long=0x%X", getLong(a)));
            } catch (Exception e) {
                println("  long err " + e.getMessage());
            }
        }
    }
}
