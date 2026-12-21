using UnityEngine;

// Mueve al Hombre Araña hacia puntos aleatorios de una caja, con velocidad y pausas aleatorias.
public class SpiderManMovement : MonoBehaviour
{
    public MyVector3 areaSize = new MyVector3(4f, 2f, 3f);   // medio tamaño de la caja
    public float minSpeed = 1f;
    public float maxSpeed = 4f;
    public float minPause = 0f;
    public float maxPause = 1f;
    public float escapeTime = 2f;    // tras soltarlo, segundos en los que no se le puede atrapar

    public bool IsCaught { get; private set; }
    public bool CanBeCaught => !IsCaught && escapeTimer <= 0f;

    private MyVector3 center;
    private MyVector3 goal;
    private float speed;
    private float pauseTimer;
    private float escapeTimer;

    void Start()
    {
        center = transform.position;
        PickNewGoal();
    }

    void Update()
    {
        if (IsCaught) return;

        if (escapeTimer > 0f) escapeTimer -= Time.deltaTime;

        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;
            return;
        }

        MyVector3 pos = transform.position;
        MyVector3 toGoal = goal - pos;
        float distance = toGoal.Magnitude();

        if (distance < 0.01f)
        {
            pauseTimer = Random.Range(minPause, maxPause);
            PickNewGoal();
            return;
        }

        float step = MyMath.Min(speed * Time.deltaTime, distance);
        transform.position = pos + toGoal / distance * step;
    }

    void PickNewGoal()
    {
        goal = center + new MyVector3(Random.Range(-areaSize.x, areaSize.x),
                                      Random.Range(-areaSize.y, areaSize.y),
                                      Random.Range(-areaSize.z, areaSize.z));
        speed = Random.Range(minSpeed, maxSpeed);
    }

    // Para la lógica de agarre.
    public void SetCaught(bool caught)
    {
        IsCaught = caught;

        // Al soltarlo escapa enseguida hacia un punto nuevo.
        if (!caught)
        {
            escapeTimer = escapeTime;
            pauseTimer = 0f;
            PickNewGoal();
        }
    }
}
