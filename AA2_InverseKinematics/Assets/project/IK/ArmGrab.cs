using UnityEngine;

// Agarre de un brazo: cuando la punta llega al Hombre Araña, cierra la pinza y lo sujeta.
// Va en el mismo GameObject que GD_adam_method.
public class ArmGrab : MonoBehaviour
{
    public GD_adam_method arm;
    public SpiderManMovement spiderMan;

    public Transform fingerLeft;
    public Transform fingerRight;
    public MyVector3 fingerAxis = new MyVector3(0, 0, 1);   // eje local de giro de los dedos
    public float openAngle = 40f;                            // grados
    public float closedAngle = 5f;
    public float closeSpeed = 120f;                          // grados/s

    public float grabDistance = 0.3f;
    public float holdTime = 3f;                              // segundos que lo sujeta antes de soltarlo

    public bool IsHolding { get; private set; }

    private float currentAngle;
    private float holdTimer;
    private MyQuaternion leftRest;
    private MyQuaternion rightRest;
    private MyVector3 previousRelative;
    private bool hasPrevious;

    void Start()
    {
        currentAngle = openAngle;
        if (fingerLeft != null) leftRest = fingerLeft.localRotation;
        if (fingerRight != null) rightRest = fingerRight.localRotation;
    }

    // LateUpdate: se ejecuta cuando el brazo y el Hombre Araña ya se han movido este frame.
    void LateUpdate()
    {
        MyVector3 clawPos = arm.EndEffectorPosition;
        MyVector3 spiderPos = spiderMan.transform.position;

        // Posición del Hombre Araña relativa a la pinza, ahora y el frame anterior.
        MyVector3 relNow = spiderPos - clawPos;
        MyVector3 relPrev = hasPrevious ? previousRelative : relNow;
        previousRelative = relNow;
        hasPrevious = true;

        // Solo un brazo puede atraparlo. Usamos la distancia mínima durante todo el
        // movimiento del frame, para que no "atraviese" la pinza entre dos frames.
        if (!IsHolding && spiderMan.CanBeCaught && ClosestDistanceToClaw(relPrev, relNow) < grabDistance)
        {
            IsHolding = true;
            holdTimer = holdTime;
            spiderMan.SetCaught(true);
        }

        // Mientras lo sujeta, el Hombre Araña se queda en la punta del brazo; luego lo suelta.
        if (IsHolding)
        {
            spiderMan.transform.position = clawPos;
            holdTimer -= Time.deltaTime;
            if (holdTimer <= 0f)
            {
                IsHolding = false;
                spiderMan.SetCaught(false);
            }
        }

        // Abrir / cerrar la pinza suavemente.
        float goalAngle = IsHolding ? closedAngle : openAngle;
        float maxStep = closeSpeed * Time.deltaTime;
        currentAngle += MyMath.Clamp(goalAngle - currentAngle, -maxStep, maxStep);
        ApplyFingers();
    }

    // Distancia mínima entre la pinza (origen) y el segmento a -> b que ha recorrido el
    // Hombre Araña relativo a ella: proyectamos el origen sobre el segmento.
    float ClosestDistanceToClaw(MyVector3 a, MyVector3 b)
    {
        MyVector3 d = b - a;
        float lengthSq = d.SqrMagnitude();
        if (lengthSq < 1e-8f) return a.Magnitude();

        float t = MyMath.Clamp(-MyVector3.Dot(a, d) / lengthSq, 0f, 1f);
        return (a + d * t).Magnitude();
    }

    // Esfera de agarre en la punta: verde = puede atraparlo, rojo = no (sujetándolo o escapando).
    void OnDrawGizmos()
    {
        if (arm == null || arm.joints == null || arm.joints.Count == 0) return;

        MyVector3 claw = Application.isPlaying ? arm.EndEffectorPosition
                                               : (MyVector3)arm.joints[arm.joints.Count - 1].position;
        bool canCatch = spiderMan != null && spiderMan.CanBeCaught && !IsHolding;

        Gizmos.color = canCatch ? Color.green : Color.red;
        Gizmos.DrawWireSphere(claw, grabDistance);
    }

    void ApplyFingers()
    {
        float rad = MyMath.DegreesToRadians(currentAngle);
        if (fingerLeft != null)
            fingerLeft.localRotation = MyQuaternion.Multiply(leftRest, new MyQuaternion(fingerAxis, rad));
        if (fingerRight != null)
            fingerRight.localRotation = MyQuaternion.Multiply(rightRest, new MyQuaternion(fingerAxis, -rad));
    }
}
