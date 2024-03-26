using System.Collections.Generic;

public class LevelDataComplete : ADataRequest
{
    public int stage;
    public int level;
    public long time;

    public LevelDataComplete(int stage, int level, long time)
    {
        this.stage = stage;
        this.level = level;
        this.time = time;
    }
}