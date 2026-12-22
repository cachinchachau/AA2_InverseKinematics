using System;
using UnityEngine;

[Serializable]
public struct MyVector2
{
    public MyVector2(float _x, float _y) { x = _x; y = _y; }

    public float x;
    public float y;

    // Hace la conversión de los vectores de Unity a los nuestros
    public static implicit operator Vector2(MyVector2 v)
    {
        return new Vector2(v.x, v.y);
    }
    public static implicit operator MyVector2(Vector2 v)
    {
        return new MyVector2(v.x, v.y);
    }
    public static implicit operator MyVector2(Vector3 v)
    {
        return new MyVector2(v.x, v.y);
    }

    public float Magnitude()
    {
        return MyMath.Sqrt(x * x + y * y);
    }
}
