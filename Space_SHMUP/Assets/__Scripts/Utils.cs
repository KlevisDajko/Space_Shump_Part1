using UnityEngine;

public class Utils : MonoBehaviour
{
    // Uses De Casteljau's algorithm to calculate a Bezier curve.
    // Reference: https://www.habrador.com/tutorials/interpolation/2-bezier-curve/
    public static Vector3 Bezier(float u, params Vector3[] points)
    {
        Vector3[] temp = (Vector3[])points.Clone();

        for (int n = temp.Length - 1; n > 0; n--)
        {
            for (int i = 0; i < n; i++)
            {
                temp[i] = Vector3.LerpUnclamped(
                    temp[i], temp[i + 1], u);
            }
        }

        return temp[0];
    }
}