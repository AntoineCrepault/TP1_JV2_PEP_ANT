using UnityEngine;
using UnityEngine.Audio;

public abstract class Projectile : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] private float shootingForce = 2f;

    void Start()
    {
        rb  = this.GetComponent<Rigidbody>();
    }
    public void Shoot(Transform shooterTransform)
    {
        transform.SetPositionAndRotation(shooterTransform.position, shooterTransform.rotation);
        gameObject.SetActive(true);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(shooterTransform.forward * shootingForce, ForceMode.Impulse);
    }
}
