using System.Collections.Generic;
using UnityEngine;

// IK de un brazo de N segmentos en 3D por gradiente descendente (Adam).
// Un componente por brazo; theta = 0 es la pose inicial de la escena.
public class GD_adam_method : MonoBehaviour
{
    [Tooltip("Base -> ... -> punta. 4–7 segmentos = 5–8 transforms.")]
    public List<Transform> joints = new List<Transform>();
    public Transform target;

    [Header("Gradiente descendente")]
    public float alpha = 0.02f;              // learning rate (radianes por iteración)
    public int iterationsPerFrame = 20;
    public float tolerance = 0.0025f;        // coste (distancia al cuadrado) aceptable
    private float gradientStep = 0.0001f;    // h de la derivada numérica

    [Header("Movimiento realista")]
    public float maxBendAngle = 60f;         // límite por eje y articulación (grados)
    public float maxAngularSpeed = 120f;     // velocidad máx. visible de cada ángulo (grados/s)
    public float smoothness = 8f;            // cuanto más alto, más rápido sigue al solver
    public float bendPenalty = 0.02f;        // peso de la penalización por doblar articulaciones
    [Tooltip("Si el target está más lejos que esto de la base, el brazo se retrae a su pose inicial. 0 = siempre lo sigue.")]
    public float activationDistance = 0f;

    // Parámetros del método Adam
    private float beta1 = 0.9f;
    private float beta2 = 0.999f;
    private float epsilon = 1e-8f;
    private float beta1PowT = 1f;            // beta1^t acumulado (evita Pow)
    private float beta2PowT = 1f;
    private float[] m_t;
    private float[] v_t;

    // Estado del brazo
    private int segmentCount;
    private float[] lengths;
    private MyVector3[] restDirs;            // dirección de cada segmento en reposo (espacio del padre de la base)
    private MyVector3[] bendAxisA;           // ejes de flexión, perpendiculares al segmento
    private MyVector3[] bendAxisB;
    private MyQuaternion[] restRotations;    // rotación inicial de cada joint (espacio del padre de la base)

    private float[] theta;                   // ángulos que calcula el solver
    private float[] displayTheta;            // ángulos que se muestran (persiguen a theta suavemente)
    private float[] gradient;
    private MyVector3[] fkPositions;
    private MyQuaternion[] fkRotations;

    // Info útil para la lógica de agarre
    public float DistanceToTarget { get; private set; }
    public MyVector3 EndEffectorPosition => fkPositions[segmentCount];


    void Start()
    {
        segmentCount = joints.Count - 1;
        if (segmentCount < 4 || segmentCount > 7)
            Debug.LogWarning(name + ": el brazo tiene " + segmentCount + " segmentos (el enunciado pide 4–7).");

        int n = 2 * segmentCount;
        theta = new float[n];
        displayTheta = new float[n];
        gradient = new float[n];
        m_t = new float[n];
        v_t = new float[n];

        lengths = new float[segmentCount];
        restDirs = new MyVector3[segmentCount];
        bendAxisA = new MyVector3[segmentCount];
        bendAxisB = new MyVector3[segmentCount];
        restRotations = new MyQuaternion[joints.Count];
        fkPositions = new MyVector3[joints.Count];
        fkRotations = new MyQuaternion[segmentCount];

        // Guardamos la pose inicial en el espacio del padre de la base, para que
        // el brazo siga al cuerpo del Dr. Octopus si este se mueve o gira.
        MyQuaternion invFrame = BaseFrame().Conjugate();

        for (int i = 0; i < segmentCount; i++)
        {
            MyVector3 segment = (MyVector3)joints[i + 1].position - (MyVector3)joints[i].position;
            lengths[i] = segment.Magnitude();
            restDirs[i] = invFrame.Rotate(segment).Normalize();

            // Dos ejes perpendiculares al segmento: flexión sin torsión.
            MyVector3 axisA = MyVector3.Cross(restDirs[i], MyVector3.up);
            if (axisA.SqrMagnitude() < 1e-6f)
                axisA = MyVector3.Cross(restDirs[i], MyVector3.right);
            bendAxisA[i] = axisA.Normalize();
            bendAxisB[i] = MyVector3.Cross(bendAxisA[i], restDirs[i]).Normalize();
        }

        for (int i = 0; i < joints.Count; i++)
            restRotations[i] = MyQuaternion.Multiply(invFrame, joints[i].rotation);

        ForwardKinematics(displayTheta, fkPositions, fkRotations);
    }


    void Update()
    {
        MyVector3 basePos = joints[0].position;
        MyVector3 targetPos = target.position;

        bool targetInRange = activationDistance <= 0f
            || MyVector3.Distance(basePos, targetPos) <= activationDistance;

        if (targetInRange)
        {
            for (int it = 0; it < iterationsPerFrame; it++)
            {
                if (DistanceCost(theta, targetPos) <= tolerance) break;
                CalculateGradient(targetPos);
                AdamStep();
            }
        }
        else
        {
            // Retraerse: volver a la pose inicial (theta = 0) y olvidar el momento de Adam.
            for (int k = 0; k < theta.Length; k++) { theta[k] = 0f; m_t[k] = 0f; v_t[k] = 0f; }
        }

        // Suavizado: los ángulos visibles se acercan a los del solver con velocidad limitada.
        // Se acercan una fracción de la distancia cada frame (frena al llegar) sin pasar de la velocidad máxima.
        float maxStep = MyMath.DegreesToRadians(maxAngularSpeed) * Time.deltaTime;
        float fraction = MyMath.Min(1f, smoothness * Time.deltaTime);
        for (int k = 0; k < theta.Length; k++)
            displayTheta[k] += MyMath.Clamp((theta[k] - displayTheta[k]) * fraction, -maxStep, maxStep);

        ApplyPose();
        DistanceToTarget = MyVector3.Distance(EndEffectorPosition, targetPos);
    }


    // Rotación del "mundo" del brazo: la del padre de la base (o identidad).
    MyQuaternion BaseFrame()
    {
        Transform parent = joints[0].parent;
        return parent != null ? (MyQuaternion)parent.rotation : MyQuaternion.IdentityQuaternion();
    }


    // Cinemática directa: a partir de los ángulos devuelve la posición de la punta.
    // Si se pasan arrays, también rellena la posición de cada joint y la rotación de cada segmento.
    MyVector3 ForwardKinematics(float[] angles, MyVector3[] positions, MyQuaternion[] rotations)
    {
        MyVector3 p = joints[0].position;
        MyQuaternion q = BaseFrame();
        if (positions != null) positions[0] = p;

        for (int i = 0; i < segmentCount; i++)
        {
            // Cada segmento hereda la rotación de los anteriores y añade su propia flexión.
            MyQuaternion bendA = new MyQuaternion(bendAxisA[i], angles[2 * i]);
            MyQuaternion bendB = new MyQuaternion(bendAxisB[i], angles[2 * i + 1]);
            q = MyQuaternion.Multiply(q, MyQuaternion.Multiply(bendA, bendB));

            p = p + q.Rotate(restDirs[i] * lengths[i]);

            if (rotations != null) rotations[i] = q;
            if (positions != null) positions[i + 1] = p;
        }
        return p;
    }


    // Error de posición: distancia al cuadrado entre la punta y el target.
    float DistanceCost(float[] angles, MyVector3 targetPos)
    {
        MyVector3 end = ForwardKinematics(angles, null, null);
        return (end - targetPos).SqrMagnitude();
    }

    // Función de coste: error de posición + penalización por doblarse.
    // La penalización evita que los ángulos que casi no influyen (p.ej. la muñeca)
    // se muevan sin control, y hace que el brazo prefiera poses poco dobladas.
    float Cost(float[] angles, MyVector3 targetPos)
    {
        float bend = 0f;
        for (int k = 0; k < angles.Length; k++)
            bend += angles[k] * angles[k];

        return DistanceCost(angles, targetPos) + bendPenalty * bend;
    }


    // Gradiente numérico (diferencias hacia delante) respecto a cada ángulo.
    void CalculateGradient(MyVector3 targetPos)
    {
        float baseCost = Cost(theta, targetPos);
        for (int k = 0; k < theta.Length; k++)
        {
            float old = theta[k];
            theta[k] = old + gradientStep;
            gradient[k] = (Cost(theta, targetPos) - baseCost) / gradientStep;
            theta[k] = old;
        }
    }


    // Un paso de Adam: learning rate adaptativo por ángulo + límites de articulación.
    void AdamStep()
    {
        beta1PowT *= beta1;
        beta2PowT *= beta2;
        float limit = MyMath.DegreesToRadians(maxBendAngle);

        for (int k = 0; k < theta.Length; k++)
        {
            m_t[k] = beta1 * m_t[k] + (1 - beta1) * gradient[k];
            v_t[k] = beta2 * v_t[k] + (1 - beta2) * gradient[k] * gradient[k];

            float m_hat = m_t[k] / (1 - beta1PowT);
            float v_hat = v_t[k] / (1 - beta2PowT);

            theta[k] -= alpha * m_hat / (MyMath.Sqrt(v_hat) + epsilon);
            theta[k] = MyMath.Clamp(theta[k], -limit, limit);
        }
    }


    // Coloca los transforms del brazo según los ángulos visibles.
    void ApplyPose()
    {
        ForwardKinematics(displayTheta, fkPositions, fkRotations);

        // La base no se mueve (la mueve el cuerpo), solo rota.
        joints[0].rotation = MyQuaternion.Multiply(fkRotations[0], restRotations[0]);
        for (int i = 1; i < joints.Count; i++)
        {
            // La punta conserva la orientación del último segmento.
            MyQuaternion segmentRot = fkRotations[i < segmentCount ? i : segmentCount - 1];
            joints[i].position = fkPositions[i];
            joints[i].rotation = MyQuaternion.Multiply(segmentRot, restRotations[i]);
        }
    }


    // Alcance máximo del brazo: suma de las longitudes de los segmentos.
    public float Reach()
    {
        float reach = 0f;
        for (int i = 0; i + 1 < joints.Count; i++)
            reach += MyVector3.Distance(joints[i].position, joints[i + 1].position);
        return reach;
    }

    // Al seleccionar el brazo: esfera amarilla = alcance, cian = activationDistance.
    void OnDrawGizmosSelected()
    {
        if (joints == null || joints.Count < 2 || joints[0] == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(joints[0].position, Reach());

        if (activationDistance > 0f)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(joints[0].position, activationDistance);
        }
    }
}
