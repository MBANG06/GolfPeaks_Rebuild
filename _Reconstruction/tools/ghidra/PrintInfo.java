import ghidra.app.script.GhidraScript;
public class PrintInfo extends GhidraScript {
    public void run() throws Exception {
        println("imageBase=" + currentProgram.getImageBase());
        println("minAddr=" + currentProgram.getMinAddress() + " maxAddr=" + currentProgram.getMaxAddress());
        println("lang=" + currentProgram.getLanguageID());
    }
}
