public static class Rotation2D {

	public static MyVector2 MatrixRot(MyVector2 p, float angle) { 
	
		float c = (float)MyMath.Cos(angle);
		float s = (float)MyMath.Sin(angle);

		float newX = c * p.x - s * p.y;
		float newY = s * p.x + c * p.y;

		return new MyVector2(newX, newY);
	
	}


	public static MyVector2 ComplexRot(MyVector2 p, float angle) {

		Complex z = new Complex(p.x, p.y);

		Complex alpha = new Complex((float)MyMath.Cos(angle), (float)MyMath.Sin(angle));

		Complex result = Complex.Multiply(alpha , z);

		return new MyVector2(result.real, result.imag);
	
	}


}