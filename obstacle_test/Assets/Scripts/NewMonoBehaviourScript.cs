using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float boundary = 8f;

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        
        transform.Translate(Vector3.right * moveInput * moveSpeed * Time.deltaTime);
        
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -boundary, boundary);
        transform.position = pos;
    }
}