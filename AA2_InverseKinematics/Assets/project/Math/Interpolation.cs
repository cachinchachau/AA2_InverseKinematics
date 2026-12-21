public static class Interpolation
{
	public static MyQuaternion SLERP( MyQuaternion q_0 , MyQuaternion q_1, float t)
	{
		float dot = MyQuaternion.ScalarProduct(q_0, q_1);
		dot = MyMath.Clamp(dot, -1f, 1f);
		float Omega = MyMath.Acos(dot);

        if (dot < 0f)
        {
            q_1 = MyQuaternion.ProductByScalar(q_1, -1f);
            dot = -dot;
        }

        dot = MyMath.Clamp(dot, -1f, 1f);

        if (dot > 0.9995f)
        {
            MyQuaternion lerp = MyQuaternion.Sum(MyQuaternion.ProductByScalar(q_0, 1f - t),
                                                 MyQuaternion.ProductByScalar(q_1, t));
            return lerp.Normalize();
        }

        float s_t = (float)MyMath.Sin(t * Omega);
		float tau = 1 - t;
		float s_tau = (float)MyMath.Sin(tau * Omega);
		float s_omega = (float)MyMath.Sin(Omega); // qué pasa si es pequeño?

		MyQuaternion q_t = MyQuaternion.Sum(MyQuaternion.ProductByScalar(q_0, s_tau /s_omega ),
			               MyQuaternion.ProductByScalar(q_1, s_t / s_omega));

		return q_t;

	}

	public static MyQuaternion SLERP(MyQuaternion q_0, float angle, MyVector3 axis, float time) { 
	 
		MyQuaternion finalQuaternion = new MyQuaternion(axis, angle);

		return SLERP(q_0, finalQuaternion, time);
	
	}
}
