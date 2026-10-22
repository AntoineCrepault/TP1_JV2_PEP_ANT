using UnityEngine;

public class Hover : MonoBehaviour
{

    //Ref: https://medium.com/codex/add-a-hover-animation-to-an-object-in-unity-c-in-20-sec-3ff703cca2cb
    [SerializeField] private float amplitude = 0.01f;
    [SerializeField] private float speed = 1.5f;
    private void Update()
    {
        Vector3 p = transform.position;
        p.y += amplitude * Mathf.Cos(Time.time * speed);
        transform.position = p;
    }
}