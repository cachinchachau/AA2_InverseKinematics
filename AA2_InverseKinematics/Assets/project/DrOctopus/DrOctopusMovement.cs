using UnityEngine;
using UnityEngine.InputSystem;

// Movimiento WASD del Dr. Octopus en el plano XZ; gira para mirar hacia donde se mueve.
public class DrOctopusMovement : MonoBehaviour
{
    public float speed = 4f;
    public float turnSpeed = 360f;   // grados/s

    public Transform cameraTransform; // si se deja vacío usa la cámara principal

    private float yaw;               // rotación actual sobre Y (rad)

    void Start()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        MyVector3 forward = transform.forward;
        yaw = MyMath.Atan2(forward.x, forward.z);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        MyVector3 input = MyVector3.zero;
        if (kb.wKey.isPressed) input.z += 1f;
        if (kb.sKey.isPressed) input.z -= 1f;
        if (kb.dKey.isPressed) input.x += 1f;
        if (kb.aKey.isPressed) input.x -= 1f;

        if (input.SqrMagnitude() < 0.01f) return;

        // W = hacia donde mira la cámara (aplanado al suelo), D = su derecha.
        MyVector3 dir = input.Normalize();
        if (cameraTransform != null)
        {
            MyVector3 camForward = cameraTransform.forward;
            camForward.y = 0f;
            camForward = camForward.Normalize();
            MyVector3 camRight = MyVector3.Cross(MyVector3.up, camForward);
            dir = (camRight * dir.x + camForward * dir.z).Normalize();
        }
        transform.position = (MyVector3)transform.position + dir * (speed * Time.deltaTime);

        // Girar hacia la dirección de movimiento por el camino más corto, con velocidad limitada.
        float goalYaw = MyMath.Atan2(dir.x, dir.z);
        float diff = goalYaw - yaw;
        if (diff > MyMath.PI) diff -= MyMath.TwoPi;
        if (diff < -MyMath.PI) diff += MyMath.TwoPi;

        float maxStep = MyMath.DegreesToRadians(turnSpeed) * Time.deltaTime;
        yaw += MyMath.Clamp(diff, -maxStep, maxStep);
        if (yaw > MyMath.PI) yaw -= MyMath.TwoPi;
        if (yaw < -MyMath.PI) yaw += MyMath.TwoPi;
        transform.rotation = new MyQuaternion(MyVector3.up, yaw);
    }
}
