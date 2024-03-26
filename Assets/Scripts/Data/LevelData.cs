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
    private string[] color = new[] {"#69FF53", "#F8FF34", "#B6FF33", "#FFE833", "#FFC633", "#FF9E33", "#FF7833",  "#FF4033","#FF3381","#FF33D4", "#C433FF","#8433FF","#4333FF","#337BFF","#33CBFF","#33FFE5" };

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
            var i = Random.Range(0, 3);
            var points = a.Split(",").Select(int.Parse).ToArray();
            var startRangeColorOne = 0.3f + (0.6f / (id + 1));
            var startRangeColorTwo = 0f;
            var c = new Color(Random.Range(i == 0 ? startRangeColorOne : startRangeColorTwo, 1f),Random.Range(i == 1 ? startRangeColorOne : startRangeColorTwo, 1f),Random.Range(i == 2 ? startRangeColorOne : startRangeColorTwo, 1f), 1f);
            var p = new PointAcross(id, points, c);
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

    public PointAcross(int id, int[] points, Color color)
    {
        this.id = id;
        this.points = points;
        this.color = color; //ColorUtility.TryParseHtmlString(color, out var c) ? c : Color.white;
    }
}
