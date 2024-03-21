using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelData : MonoBehaviour
{
    [SerializeField] private TextAsset text;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(text.ToString().Split()[0]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
