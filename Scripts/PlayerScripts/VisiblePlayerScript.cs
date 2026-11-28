using UnityEngine;

public class VisiblePlayerScript : MonoBehaviour
{
    public float rotateSpeed = 10f;      // How fast the visible player catches up
    public float inputRotateSpeed = 20f; // How fast the target direction changes

    private Quaternion targetRotation;

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // No input? Keep current target rotation
        if (horizontal != 0 || vertical != 0)
        {
            Vector3 dir = new Vector3(horizontal, 0f, vertical).normalized;

            // Instant target rotation (gameplay responsiveness)
            targetRotation = Quaternion.LookRotation(dir);
        }

        // Smoothly rotate visible player toward target rotation
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );
    }
}
