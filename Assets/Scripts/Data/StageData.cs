using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;


public class StageData : ADataRequest
{
    public List<StageComplete> stageCompletes;

    public StageData(string data = "")
    {
        stageCompletes = new List<StageComplete>();

        if(data == "")
        {
            var currentStage = new StageComplete
            {
                stage = 0,
                levelInStageComplete = new List<LevelInStageComplete>()
            };
            stageCompletes.Add(currentStage);
            return;
        }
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

    public StageComplete(JToken levelData = null)
    {
        if (levelData != null)
        {
            levelInStageComplete = new List<LevelInStageComplete>();
            stage = int.Parse(levelData["stage"]!.ToString());
            
            foreach (var l in levelData["levelInStageComplete"]!.ToList())
            {
                var lIS = new LevelInStageComplete(int.Parse(l["level"]!.ToString()),
                    long.Parse(l["time"]!.ToString()));
                levelInStageComplete.Add(lIS);
            }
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