using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 20.0f;
    void Update()
    {
        transform.Rotate(0, Time.deltaTime*rotationSpeed, 0);
    }
}
