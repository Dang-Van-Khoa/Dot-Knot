using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelData
{
    public int level;
    public int edges;
    public float cellsize => 10f / edges;
    public List<PointAcross> pointAcross;
    private string[] color = new[] {"#26FF00", "#0093FF", "#FF1500", "#E500FF", "#FFA600", "#FF6000", "#7F00FF",  "#00FDFF","#A89EFF","#9875FF", "#002757","#572D00","#419D5F","#B27C49","#3A359D","#9A0041" };

    public LevelData(TextAsset textData, int levelShow)
    {
        var l = textData.ToString().Split()[levelShow];
        
        var levelAndEdges = l.Split(",,;")[0];
        level = int.Parse(levelAndEdges.Split(",")[0]);
        edges = int.Parse(levelAndEdges.Split(",")[1]);
        var across = l.Split(",,;")[1];
        pointAcross = new List<PointAcross>();
        var id = 0;
        foreach (var a in across.Split(";"))
        {
            var points = a.Split(",").Select(int.Parse).ToArray();
            var p = new PointAcross(id, points, color[id]);
            pointAcross.Add(p);
            id++;
        }
    }
}

public class PointAcross
{
    public int id;
    public int[] points;
    public Color color;

    public PointAcross(int id, int[] points, string color)
    {
        this.id = id;
        this.points = points;
        this.color = ColorUtility.TryParseHtmlString(color, out var c) ? c : Color.white;
    }
}
