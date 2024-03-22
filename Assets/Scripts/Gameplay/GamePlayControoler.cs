using System;
using Unity.Mathematics;
using UnityEngine;

public class GamePlayControoler : MonoBehaviour
{
    [SerializeField] private TextAsset textData;
    [SerializeField] private TextAsset textDataTutorial;
    [SerializeField] private LineRenderer lr;
    [SerializeField] private Camera camera;
    [SerializeField] private SpriteRenderer circle;
    private void Start()
    {
        var l = new LevelData(textData);
        var grid = new Grid(l.edges, l.edges, l.cellsize, Vector2.one * -(l.edges * l.cellsize / 2f), DrawLineGrid);
        
        for (int i = 0; i < l.edges; i++)
        {
            for (int j = 0; j < l.edges; j++)
            {
                var c = Instantiate(circle, new Vector2(i * l.cellsize -(l.edges * l.cellsize / 2f) + l.cellsize / 2f, j * l.cellsize -(l.edges * l.cellsize / 2f) + l.cellsize / 2f), quaternion.identity, transform);
                c.Show();
            }
        }
    }

    private void DrawLineGrid(Vector3[] pos)
    {
        var line = Instantiate(lr, transform);
        line.positionCount = 2;
        line.SetPositions(pos);
        line.Show();
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            var mouseWorldPos = camera.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0f;
            Debug.Log(mouseWorldPos);
        }
    }
}