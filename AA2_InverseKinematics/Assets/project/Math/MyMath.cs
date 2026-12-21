public static class MyMath
{
    public const float PI = 3.14159265358979f;
    public const float TwoPi = 2f * PI;
    public const float HalfPi = PI / 2f;
    public const float Infinity = float.PositiveInfinity;

    public static float Sin(float x)
    {
        x = x - TwoPi * Floor(x / TwoPi + 0.5f);

        if (x > HalfPi) x = PI - x;
        else if (x < -HalfPi) x = -PI - x;

        float term = x;
        float sum = x;
        float x2 = x * x;
        for (int n = 1; n <= 8; n++)
        {
            term *= -x2 / ((2 * n) * (2 * n + 1));
            sum += term;
        }
        return sum;
    }

    public static float Cos(float x)
    {
        return Sin(x + HalfPi);
    }

    public static float Sqrt(float x)
    {
        if (x < 0f) return float.NaN;
        if (x == 0f || float.IsPositiveInfinity(x)) return x;

        float guess = x >= 1f ? x * 0.5f : 1f;
        for (int i = 0; i < 100; i++)
        {
            float next = 0.5f * (guess + x / guess);
            if (Abs(next - guess) <= 1e-7f * next) // converged
                return next;
            guess = next;
        }
        return guess;
    }
    public static float Acos(float x)
    {
        if (x > 1f || x < -1f) return float.NaN;
        if (x == 1f) return 0f;
        if (x == -1f) return PI;

        float low = 0f;
        float high = PI;
        for (int i = 0; i < 40; i++)
        {
            float mid = (low + high) * 0.5f;
            if (Cos(mid) > x)
                low = mid;
            else
                high = mid;
        }
        return (low + high) * 0.5f;
    }

    public static float Abs(float x)
    {
        return x < 0f ? -x : x;
    }

    public static float Floor(float x)
    {
        int i = (int)x;
        return (x < i) ? i - 1 : i;
    }

    public static float Atan2(float y, float x)
    {
        if (x == 0f && y == 0f) return 0f;

        float ax = Abs(x), ay = Abs(y);

        bool swap = ay > ax;
        float z = swap ? ax / ay : ay / ax;
        float z2 = z * z;

        float a = z * (0.9998660f + z2 * (-0.3302995f + z2 * (0.1801410f
                    + z2 * (-0.0851330f + z2 * 0.0208351f))));

        if (swap) a = HalfPi - a;
        if (x < 0f) a = PI - a; 
        if (y < 0f) a = -a;

        return a;
    }

    public static float Clamp(float value, float min, float max)
    {
        if (value < min) return min;
        if (value > max) return max;
        
        return value;
    }

    public static float Min(float a, float b)
    {
        if (a < b) return a;
        return b;
    }


    public static float DegreesToRadians(float a)
    {
        return a * MyMath.PI / 180f;
    }

    public static float RadiansToDegrees(float a)
    {
        return a * 180f / MyMath.PI;
    }
}