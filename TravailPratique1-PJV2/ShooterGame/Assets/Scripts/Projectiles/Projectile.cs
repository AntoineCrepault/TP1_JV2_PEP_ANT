using UnityEngine;
using UnityEngine.Audio;

public abstract class Projectile : MonoBehaviour
{
    protected Rigidbody rb;
    [SerializeField] private float shootingForce = 2f;
    [SerializeField] protected int damage;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Shoot(Transform shooterTransform)
    {
        transform.SetLocalPositionAndRotation(shooterTransform.position, shooterTransform.rotation);
        gameObject.SetActive(true);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(shooterTransform.forward * shootingForce, ForceMode.Impulse);
    }

    virtual public void OnHitEffect()
    {
    }
}
