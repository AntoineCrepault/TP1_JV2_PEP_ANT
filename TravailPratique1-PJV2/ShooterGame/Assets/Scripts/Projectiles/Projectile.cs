using UnityEngine;
using UnityEngine.Audio;

public abstract class Projectile : MonoBehaviour
{
    protected Rigidbody rb;
    protected Vector3 originalScale;

    protected bool hit;

    [SerializeField] private float shootingForce = 2f;
    [SerializeField] protected int damage;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;
    }

    public void Shoot(Transform shooterTransform)
    {
        transform.SetLocalPositionAndRotation(shooterTransform.position, shooterTransform.rotation);
        gameObject.SetActive(true);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(shooterTransform.forward * shootingForce, ForceMode.Impulse);
    }
    void OnCollisionEnter(Collision collision)
    {
        if (hit) return;
        OnHitEffect();
    }
    virtual public void OnHitEffect()
    {
    }

    public int getDamage()
    {
        return damage;
    }
    public void StopPhysics()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
