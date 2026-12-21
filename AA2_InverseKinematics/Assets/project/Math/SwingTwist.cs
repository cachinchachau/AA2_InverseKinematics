// Descomposición swing-twist respecto al eje Z local:  q = q_swing * q_twist
public class SwingTwist
{
    public static float Clamp(float angle, float min, float max)
    {
        return MyMath.Clamp(angle, min, max);
    }

    public static void Decompose(MyQuaternion q, out MyQuaternion swing, out MyQuaternion twist)
    {
        q = q.Normalize();

        float length = MyMath.Sqrt(q.w * q.w + q.z * q.z);

        // Caso singular: swing de 180º, el twist no está definido -> twist identidad
        if (length < 1e-6f)
            twist = MyQuaternion.IdentityQuaternion();
        else
            twist = new MyQuaternion(q.w / length, 0f, 0f, q.z / length);

        //q = q_swing * q_twist
        //q_swing = q * (q_twist)^{-1} || q_swing = q * (q_twist.conjugated())

        swing = MyQuaternion.Multiply(q, twist.Conjugate());
        swing = swing.Normalize();

    }

    // Devuelve el swing como vector 2D (eje * ángulo) en el plano XY
    public static MyVector2 GetAxisSwing(MyQuaternion swing)
    {
        // Forzamos w >= 0 para obtener el ángulo en [0, PI]
        if (swing.w < 0f) swing = MyQuaternion.ProductByScalar(swing, -1f);

        float length = MyMath.Sqrt(swing.x * swing.x + swing.y * swing.y);

        if (length < 1e-6f) return new MyVector2(0f, 0f);   // sin swing

        float angle = 2f * MyMath.Atan2(length, swing.w);

        return new MyVector2(swing.x * angle/length, swing.y * angle / length);
    }

    public static MyQuaternion FromSwingCoordinates(MyVector2 swing)
    {
        float angle = MyMath.Sqrt(swing.x * swing.x + swing.y * swing.y);

        if (angle < 1e-6f) return MyQuaternion.IdentityQuaternion();   // sin swing

        MyVector3 axis = new MyVector3(swing.x / angle, swing.y / angle, 0);

        return new MyQuaternion(axis, angle);
    }

    // Ángulo de twist en (-PI, PI]
    public static float GetTwistAngle(MyQuaternion twist)
    {
        if (twist.w < 0f) twist = MyQuaternion.ProductByScalar(twist, -1f);
        return 2f * MyMath.Atan2(twist.z, twist.w);
    }

}
