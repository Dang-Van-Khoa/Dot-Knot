using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


public class Stage : ADataRequest
{
    public List<StageComplete> stageCompletes;

    public Stage(string data)
    {
        stageCompletes = new List<StageComplete>();
        if(data == "") return;
        var stageData = JObject.Parse(data);

        foreach (var s in stageData["stageCompletes"]!.ToList())
        {
            var stage = new StageComplete(s);
            stageCompletes.Add(stage);
        }
    }
}

public class StageComplete
{
    public int stage;
    public List<LevelInStageComplete> levelInStageComplete;

    public StageComplete(JToken levelData)
    {
        stage = int.Parse(levelData["stage"]!.ToString());
        levelInStageComplete = new List<LevelInStageComplete>();
        foreach (var l in levelData["levelInStageComplete"]!.ToList())
        {
            var lIS = new LevelInStageComplete(int.Parse(l["level"]!.ToString()), long.Parse(l["time"]!.ToString()));
            levelInStageComplete.Add(lIS);
        }
    }
}

public class LevelInStageComplete
{
    public int level;
    public long time;
    
    public LevelInStageComplete(int level, long time)
    {
        this.level = level;
        this.time = time;
    }
}