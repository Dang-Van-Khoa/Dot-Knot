using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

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
    
    public static void Hide(this GameObject obj)
    {
        obj.SetActive(false);
    }

    public static void Show(this GameObject obj)
    {
        obj.SetActive(true);
    }
    
    public static Vector3 FindPositionHaveDirection(this Vector3 direction, Vector2 origin, float distance)
    {
        return new Vector3(direction.normalized.x * distance + origin.x, direction.normalized.y * distance + origin.y);
    }
    
    public static Coroutine WaitNewFrame(this MonoBehaviour obj, Action cb)
    {
        if (obj && obj.gameObject.activeInHierarchy)
            return obj.StartCoroutine(IWaitNewFrame(cb));
        return null;
    }

    public static Coroutine WaitEndFrame(this MonoBehaviour obj, Action cb)
    {
        if (obj.gameObject.activeInHierarchy)
            return obj.StartCoroutine(IWaitEndFrame(cb));
        return null;
    }

    public static Coroutine WaitTimeout(this MonoBehaviour obj, Action cb, float delay)
    {
        if (obj != null && obj.gameObject.activeInHierarchy)
            return obj.StartCoroutine(IWaitTimeout(cb, delay));
        return null;
    }

    private static IEnumerator IWaitNewFrame(Action cb)
    {
        yield return null;
        cb.Invoke();
    }

    private static IEnumerator IWaitEndFrame(Action cb)
    {
        yield return new WaitForEndOfFrame();
        cb.Invoke();
    }

    private static IEnumerator IWaitTimeout(Action cb, float delay)
    {
        yield return new WaitForSeconds(delay);
        cb.Invoke();
    }

    public static void DestroyChildrenActive(this Transform trans)
    {
        foreach (var t in trans)
        {
            if(((Transform) t).gameObject.activeSelf)
                Object.Destroy(((Transform) t).gameObject);
        }
    }
    
    public static void DestroyChildren(this Transform trans)
    {
        foreach (var t in trans)
        {
            Object.Destroy(((Transform) t).gameObject);
        }
    }

    public static void ChangeAlpha(this SpriteRenderer s, float f)
    {
        var c = s.color;
        c.a = f;
        s.color = c;
    }
    
    public static T Cast<T>(this MonoBehaviour mono) where T : class
    {
        var t = mono as T;
        return t;
    }
    
    public static IEnumerator StartCountDownTimer(this long timeLeft, Action<long> actTimeLeft)
    {
        actTimeLeft.Invoke(timeLeft);
        var wait = new WaitForSeconds(1);
        while (timeLeft > 0)
        {
            yield return wait;
            timeLeft -= 1;
            actTimeLeft.Invoke(timeLeft);
        }
    }
    
    public static IEnumerator StartCountTimer(this long timeLeft, Action<long> actTimeLeft)
    {
        actTimeLeft.Invoke(timeLeft);
        var wait = new WaitForSeconds(1);
        while (timeLeft >= 0)
        {
            yield return wait;
            timeLeft += 1;
            actTimeLeft.Invoke(timeLeft);
        }
    }
    
    public static int IndexOfMinCompareTo(this List<float> self, float value)
    {
        var min = self.Max();
        int minIndex = 0;
        
        for (int i = 0; i < self.Count; ++i) {
            if (self[i] - value < min) {
                min = Mathf.Abs(self[i] - value);
                minIndex = i;
            }
        }

        return minIndex;
    }
}