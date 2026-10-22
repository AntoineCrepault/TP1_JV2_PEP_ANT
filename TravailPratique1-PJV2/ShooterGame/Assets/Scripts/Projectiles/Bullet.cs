using UnityEngine;

public class Bullet : Projectile
{
    [SerializeField] float onCollisionGlow = 20000;
    [SerializeField] float BaseGlow = 1000;
    [SerializeField] Color defaultColor;
    [SerializeField] Color defaultEmissionColor;
    private Renderer bulletRenderer;
    private Material bulletMaterial;

    float timer;

    protected override void Awake()
    {
        base.Awake();

        bulletRenderer = GetComponent<Renderer>();
        bulletMaterial = bulletRenderer.material;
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

    public override void OnHitEffect()
    {
        hit = true;
        setGlow(onCollisionGlow);

        StopPhysics();
        transform.localScale = Vector3.one * 1.3f;
    }

    //Référence intéressante: https://www.reddit.com/r/Unity3D/comments/x60vzg/is_there_a_way_to_manually_change_the_a_variable/
    void setGlow(float glow)
    {
        bulletMaterial.SetFloat("_EmissionIntensity", glow);
    }

    public void setColor(Color color)
    {
        bulletMaterial.SetColor("_Color", color);
    }

    public void setEmissionColor(Color color)
    {
        bulletMaterial.SetColor("_EmissionColor", color);
    }

    public void resetColors()
    {
        bulletMaterial.SetColor("_Color", defaultColor);
        bulletMaterial.SetColor("_EmissionColor", defaultEmissionColor);
    }
}