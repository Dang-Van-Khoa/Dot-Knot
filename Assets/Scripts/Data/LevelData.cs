using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelData
{
    public int level;
    public int edges;
    public float cellsize => 10f / edges;
    public List<int[]> pointAcross;

    public LevelData(TextAsset textData)
    {
        Debug.Log(textData.ToString().Split()[100]);
        var l = textData.ToString().Split()[100];
        
        var levelAndEdges = l.Split(",,;")[0];
        level = int.Parse(levelAndEdges.Split(",")[0]);
        edges = int.Parse(levelAndEdges.Split(",")[1]);
        var across = l.Split(",,;")[1];
        pointAcross = new List<int[]>();
        foreach (var a in across.Split(";"))
        {
            var points = a.Split(",").Select(int.Parse).ToArray();
            pointAcross.Add(points);
        }
    }
}
