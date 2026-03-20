using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveForce = 30f;

    private Rigidbody rb;

    [SerializeField] private FollowCamera followCamera;
    [SerializeField] private float rotationSpeed = 12f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void LateUpdate()
    {
        MatchCameraYaw();
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Get camera directions
        Vector3 forward = followCamera.transform.forward;
        Vector3 right = followCamera.transform.right;

        // Flatten (ignore vertical tilt)
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        // Build movement direction
        Vector3 move = (forward * v + right * h);

        rb.AddForce(move * moveForce);
    }

    private void MatchCameraYaw()
    {
        float cameraYaw = followCamera.GetYaw();
        Quaternion targetRotation = Quaternion.Euler(0f, cameraYaw, 0f);

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}