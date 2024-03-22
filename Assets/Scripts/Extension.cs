using UnityEngine;

public static class Extension
{
    public static void Show(this Component obj)
    {
        obj.gameObject.SetActive(true);
    }
    
    public static void Hide(this Component obj)
    {
        obj.gameObject.SetActive(false);
    }
    
    public static Vector3 FindPositionHaveDirection(this Vector3 direction, Vector2 origin, float distance)
    {
        return new Vector3(direction.normalized.x * distance + origin.x, direction.normalized.y * distance + origin.y);
    }
}