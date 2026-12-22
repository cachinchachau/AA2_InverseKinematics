using System;
using UnityEngine;

// [Serializable] para que Unity pueda mostrar/guardar MyVector3 en el Inspector
// (por ejemplo el eje de cada Hinge2d).
[Serializable]
public struct MyVector3
{
    public MyVector3(float _x, float _y, float _z) { x = _x; y = _y; z = _z; }

    public float x;
    public float y;
    public float z;

    // Propiedades (no campos estáticos mutables) para que nadie pueda modificarlas por error.
    public static MyVector3 zero    => new MyVector3(0, 0, 0);
    public static MyVector3 one     => new MyVector3(1, 1, 1);
    public static MyVector3 forward => new MyVector3(0, 0, 1);
    public static MyVector3 up      => new MyVector3(0, 1, 0);
    public static MyVector3 right   => new MyVector3(1, 0, 0);

    // Hace la conversión de los vectores de Unity a los nuestros
    public static implicit operator Vector3(MyVector3 v)
    {
        return new Vector3(v.x, v.y, v.z);
    }
    public static implicit operator MyVector3(Vector3 v)
    {
        return new MyVector3(v.x, v.y, v.z);
    }
    public static implicit operator MyVector3(MyVector2 v)
    {
        return new MyVector3(v.x, v.y, 0);
    }

    public float Magnitude()
    {
        return  MyMath.Sqrt(x*x + y*y + z*z);
    }

    public float SqrMagnitude()
    {
        return x * x + y * y + z * z;
    }

    // Devuelve una COPIA normalizada (no modifica el vector original).
    // Uso correcto: v = v.Normalize();
    public MyVector3 Normalize()
    {
        float mag = this.Magnitude();
        if (mag < 1e-8f) return zero;
        return new MyVector3(x / mag, y / mag, z / mag);
    }

    public static float Dot(MyVector3 a, MyVector3 b)
    {
        return a.x * b.x + a.y * b.y + a.z * b.z;
    }

    public static float Distance(MyVector3 a, MyVector3 b)
    {
        return (a - b).Magnitude();
    }

    public static MyVector3 operator *(MyVector3 v, float s)
    {
        return new MyVector3(v.x * s, v.y * s, v.z * s);
    }

    public static MyVector3 operator *(float s, MyVector3 v)
    {
        return v * s;
    }

    public static MyVector3 operator +(MyVector3 v, MyVector3 s)
    {
        return new MyVector3(v.x + s.x, v.y + s.y, v.z + s.z);
    }

    public static MyVector3 operator -(MyVector3 v, MyVector3 s)
    {
        return new MyVector3(v.x - s.x, v.y - s.y, v.z - s.z);
    }

    public static MyVector3 operator -(MyVector3 v)
    {
        return new MyVector3(-v.x, -v.y, -v.z);
    }

    public static MyVector3 operator /(MyVector3 v, float s)
    {
        return new MyVector3(v.x / s, v.y / s, v.z / s);
    }

    public static MyVector3 Cross(MyVector3 a, MyVector3 b)
    {
        return new MyVector3(a.y * b.z - a.z * b.y,
                             a.z * b.x - a.x * b.z,
                             a.x * b.y - a.y * b.x);
    }

    // Producto componente a componente: (a.x*b.x, a.y*b.y, a.z*b.z)
    public static MyVector3 Scale(MyVector3 a, MyVector3 b)
    {
        return new MyVector3(a.x * b.x, a.y * b.y, a.z * b.z);
    }

    public override string ToString()
    {
        return "(" + x + ", " + y + ", " + z + ")";
    }
}
