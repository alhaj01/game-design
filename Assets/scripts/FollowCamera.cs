using UnityEngine;

// A chase camera: stays behind the target and looks at it. One of these on each camera gives split-screen.
public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 9f;       // behind the car
    public float height = 4f;         // above the car
    public float lookHeight = 1.2f;   // point we look at, above the car
    public float positionSmoothing = 7f;
    public float rotationSmoothing = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 wanted = target.position - target.forward * distance + Vector3.up * height;
        transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-positionSmoothing * Time.deltaTime));

        Vector3 lookAt = target.position + Vector3.up * lookHeight;
        Quaternion look = Quaternion.LookRotation(lookAt - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-rotationSmoothing * Time.deltaTime));
    }

    // jump straight behind the target (used at the start and after a respawn)
    public void Snap()
    {
        if (target == null) return;
        transform.position = target.position - target.forward * distance + Vector3.up * height;
        transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * lookHeight - transform.position);
    }
}
