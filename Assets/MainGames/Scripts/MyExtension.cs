using UnityEngine;
using System.Linq;

public static class MyExtension
{
    public static void ClearChildren(this Transform t)
    {
        var children = t.Cast<Transform>().ToArray();

        foreach (var child in children)
        {
            Object.DestroyImmediate(child.gameObject);
        }
    }
}