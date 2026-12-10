using UnityEngine;

/// <summary>
/// Simple boat movement. W/S = throttle, A/D = steer.
/// The engine AudioSource pitch and volume follow the boat's speed,
/// so the player can hear how fast they are going in the fog.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
    [Header("Movement")]
    public float maxSpeed = 6f;
    public float acceleration = 3f;
    public float turnSpeed = 60f;

    [Header("Audio")]
    public AudioSource engineSource;     // looping engine hum
    public float minEnginePitch = 0.7f;
    public float maxEnginePitch = 1.6f;
    public AudioSource hornSource;       // player's own horn (Space)

    Rigidbody rb;
    float currentSpeed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && hornSource != null && !hornSource.isPlaying)
            hornSource.Play();

        if (engineSource != null)
        {
            float t = Mathf.Abs(currentSpeed) / maxSpeed;
            engineSource.pitch = Mathf.Lerp(minEnginePitch, maxEnginePitch, t);
            engineSource.volume = Mathf.Lerp(0.35f, 1f, t);
        }
    }

    void FixedUpdate()
    {
        float throttle = Input.GetAxis("Vertical");
        float steer = Input.GetAxis("Horizontal");

        currentSpeed = Mathf.MoveTowards(currentSpeed, throttle * maxSpeed, acceleration * Time.fixedDeltaTime);
        rb.MovePosition(rb.position + transform.forward * currentSpeed * Time.fixedDeltaTime);

        float turn = steer * turnSpeed * Time.fixedDeltaTime * Mathf.Clamp01(Mathf.Abs(currentSpeed) / 1.5f + 0.3f);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));
    }

    public float Speed => currentSpeed;
}
