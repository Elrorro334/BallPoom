using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float bounds = 7.48f;

    void Update()
    {
        float xinput = Input.GetAxisRaw("Horizontal");
        float newpositionx = transform.position.x + speed * xinput * Time.deltaTime;
        float clampedX = Mathf.Clamp(newpositionx, -bounds, bounds);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}