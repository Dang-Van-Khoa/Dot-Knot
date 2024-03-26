using Newtonsoft.Json;
using UnityEngine;

public class ADataRequest
{
    public string ToJson()
    {
        Debug.Log("Start generate json");
        var json =  JsonConvert.SerializeObject(this);
        Debug.Log($"Complete generate json: {json}");
        return json;
    }
}