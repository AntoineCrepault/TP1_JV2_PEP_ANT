using UnityEngine;

public class Bullet : Projectile
{
    [SerializeField] int damage = 1;
    [SerializeField] float onCollisionGlow = 20000;
    [SerializeField] float BaseGlow = 1000;

    float timer;
    Vector3 originalScale;

    bool hit;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        setGlow(BaseGlow);
        hit = false;
        timer = 0f;
        transform.localScale = originalScale;
    }

    void Update()
    {
        if (!hit) return;

        timer += Time.deltaTime;

        float glow = Mathf.Lerp(onCollisionGlow, onCollisionGlow * 0.5f, timer / 0.1f);
        setGlow(glow);

        if (timer >= 0.1f)
            gameObject.SetActive(false);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hit) return;
        onHitEffect();
    }

    void onHitEffect()
    {
        hit = true;
        setGlow(onCollisionGlow);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.localScale = Vector3.one * 1.3f; ;
    }

    void setGlow(float glow)
    {
        Material material = gameObject.GetComponent<Renderer>().material;
        material.SetFloat("_EmissionIntensity", glow);
    }

    public int getDamage()
    {
        return damage;
    }
}
