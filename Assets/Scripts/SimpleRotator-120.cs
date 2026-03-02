using UnityEngine;

public class FanRotator : MonoBehaviour
{
    public float speed = .1f;

    void Update()
    {
        transform.Rotate(0f, 0f, -speed * Time.deltaTime);
    }
}