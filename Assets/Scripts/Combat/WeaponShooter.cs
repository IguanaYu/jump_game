// ???Assets/Scripts/Combat/WeaponShooter.cs
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponShooter : MonoBehaviour
{
    private static readonly Vector2[] SingleMuzzleOffset = { Vector2.zero };

    [SerializeField] private PlayerRuntime playerRuntime;    // ???????
    [SerializeField] private WeaponConfig equippedWeapon;     // ???? ScriptableObject?
    [SerializeField] private Projectile projectilePrefab;     // ???????
    [SerializeField] private Transform muzzleOrigin;          // ???????

    private float fireCooldown;
    private Vector2 aimDirection = Vector2.right;
    private float lastAimHorizontalSign = 1f;

    private void Awake()
    {
        if (playerRuntime == null)
        {
            playerRuntime = GetComponent<PlayerRuntime>();
        }

        float scaleSign = Mathf.Sign(transform.localScale.x);
        if (Mathf.Approximately(scaleSign, 0f))
        {
            scaleSign = 1f;
        }

        lastAimHorizontalSign = scaleSign;
        aimDirection = new Vector2(lastAimHorizontalSign, 0f);
    }

    private void Start()
    {
        WeaponConfig runtimeWeapon = equippedWeapon;
        if (runtimeWeapon == null && playerRuntime != null && playerRuntime.PlayerStats != null)
        {
            runtimeWeapon = playerRuntime.PlayerStats.defaultWeapon; // ???? ScriptableObject?
        }

        EquipWeapon(runtimeWeapon, true);
    }

    private void Update()
    {
        if (equippedWeapon == null || projectilePrefab == null)
        {
            return;
        }

        UpdateAimDirection();

        fireCooldown -= Time.deltaTime;
        if (Input.GetKey(KeyCode.J) && fireCooldown <= 0f)
        {
            Fire();
        }
    }

    public void EquipWeapon(WeaponConfig weaponConfig, bool resetCooldown)
    {
        equippedWeapon = weaponConfig;
        if (resetCooldown)
        {
            fireCooldown = 0f;
        }
    }

    private void Fire()
    {
        if (equippedWeapon == null)
        {
            return;
        }

        ProjectileConfig projectileConfig = equippedWeapon.projectile;
        if (projectileConfig == null)
        {
            return;
        }

        float fireRate = Mathf.Max(0.01f, equippedWeapon.fireRate);
        fireCooldown = 1f / fireRate;

        Vector2 fireDirection = aimDirection.sqrMagnitude > 0.001f
            ? aimDirection.normalized
            : new Vector2(lastAimHorizontalSign, 0f);

        Vector3 basePosition = muzzleOrigin != null ? muzzleOrigin.position : transform.position;
        float baseAngle = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;
        float horizontalSign = Mathf.Abs(fireDirection.x) > 0.1f ? Mathf.Sign(fireDirection.x) : lastAimHorizontalSign;

        Vector2[] offsets = equippedWeapon.muzzleOffsets != null && equippedWeapon.muzzleOffsets.Length > 0
            ? equippedWeapon.muzzleOffsets
            : SingleMuzzleOffset;

        int burstCount = Mathf.Max(1, equippedWeapon.burstCount);
        float spreadAngle = equippedWeapon.spreadAngle;
        float step = burstCount > 1 ? spreadAngle / (burstCount - 1) : 0f;
        float start = burstCount > 1 ? -spreadAngle * 0.5f : 0f;

        for (int i = 0; i < offsets.Length; i++)
        {
            Vector2 offset = offsets[i];
            Vector3 spawnBase = basePosition + new Vector3(offset.x * horizontalSign, offset.y, 0f);

            for (int b = 0; b < burstCount; b++)
            {
                float angle = baseAngle + start + step * b;
                Vector2 direction = AngleToDirection(angle);
                SpawnProjectile(projectileConfig, spawnBase, direction); // ???????
            }
        }
    }

    private void UpdateAimDirection()
    {
        float rawX = Input.GetAxisRaw("Horizontal");
        float rawY = Input.GetAxisRaw("Vertical");

        if (rawX > 0.1f)
        {
            lastAimHorizontalSign = 1f;
        }
        else if (rawX < -0.1f)
        {
            lastAimHorizontalSign = -1f;
        }

        Vector2 desired = DetermineDiscreteDirection(rawX, rawY);
        if (desired.sqrMagnitude > 0.001f)
        {
            aimDirection = desired.normalized;
        }
        else
        {
            aimDirection = new Vector2(lastAimHorizontalSign, 0f);
        }
    }

    private Vector2 DetermineDiscreteDirection(float rawX, float rawY)
    {
        bool hasHorizontal = Mathf.Abs(rawX) > 0.1f;
        bool hasVertical = rawY > 0.1f;

        if (hasVertical && hasHorizontal)
        {
            return new Vector2(Mathf.Sign(rawX), 1f);
        }

        if (hasVertical)
        {
            return Vector2.up;
        }

        if (hasHorizontal)
        {
            return new Vector2(Mathf.Sign(rawX), 0f);
        }

        return Vector2.zero;
    }

    private void SpawnProjectile(ProjectileConfig config, Vector3 position, Vector2 direction)
    {
        Projectile instance = Instantiate(projectilePrefab, position, Quaternion.identity);
        instance.Initialize(config, direction, equippedWeapon.muzzleSpeed); // ???? ScriptableObject?
    }

    private static Vector2 AngleToDirection(float angleDegrees)
    {
        float rad = angleDegrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}
