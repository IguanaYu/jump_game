// ???Assets/Scripts/Combat/Projectile.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private ProjectileConfig projectileConfig;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Collider2D triggerCollider;

    private float remainingLife;
    private bool initialized;
    private bool hasImpacted;

    private void Reset()
    {
        body = GetComponent<Rigidbody2D>();
        triggerCollider = GetComponent<Collider2D>();
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void Awake()
    {
        if (body == null)
        {
            body = GetComponent<Rigidbody2D>();
        }

        if (triggerCollider == null)
        {
            triggerCollider = GetComponent<Collider2D>();
        }

        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void OnEnable()
    {
        hasImpacted = false;
        if (projectileConfig != null)
        {
            ApplyConfig(projectileConfig);
        }
    }

    private void Update()
    {
        if (!initialized)
        {
            return;
        }

        remainingLife -= Time.deltaTime;
        if (remainingLife <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(ProjectileConfig config, Vector2 direction, float muzzleSpeed)
    {
        projectileConfig = config;
        ApplyConfig(projectileConfig);
        Launch(direction, muzzleSpeed);
    }

    private void ApplyConfig(ProjectileConfig config)
    {
        if (config == null)
        {
            initialized = false;
            return;
        }

        remainingLife = Mathf.Max(0.01f, config.lifeSeconds);
        if (body != null)
        {
            body.gravityScale = config.gravityScale;
        }

        initialized = true;
    }

    private void Launch(Vector2 direction, float muzzleSpeed)
    {
        if (!initialized || body == null)
        {
            return;
        }

        Vector2 dir = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        float speed = Mathf.Max(0f, muzzleSpeed);

        if (projectileConfig.speedVariance > 0f)
        {
            float variance = Random.Range(-projectileConfig.speedVariance, projectileConfig.speedVariance);
            speed = Mathf.Max(0f, speed + variance);
        }

        body.velocity = dir * speed;
        transform.right = dir;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized || hasImpacted || projectileConfig == null)
        {
            return;
        }

        int otherLayerMask = 1 << other.gameObject.layer;
        if ((projectileConfig.collisionMask.value & otherLayerMask) == 0)
        {
            return;
        }

        hasImpacted = true;

        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable == null)
        {
            damageable = other.GetComponentInParent<IDamageable>();
        }

        Vector2 hitPoint = other.ClosestPoint(transform.position);
        if (damageable != null)
        {
            damageable.ApplyDamage(projectileConfig.baseDamage, hitPoint);
        }

        if (projectileConfig.hitVFX != null)
        {
            Instantiate(projectileConfig.hitVFX, hitPoint, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
