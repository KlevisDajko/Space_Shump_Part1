using UnityEngine;

[RequireComponent(typeof(EnemyShield))]
[RequireComponent(typeof(BoundsCheck))]
public class Enemy_4 : Enemy
{
    [Header("Enemy_4 Inscribed Fields")]
    public float duration = 4;

    // Uses a fixed damage value instead of the textbook weapon system.
    public float projectileDamage = 5;

    private EnemyShield thisShield;
    private Vector3 p0, p1;
    private float timeStart;
    private bool defeated = false;

    void Start()
    {
        thisShield = GetComponent<EnemyShield>();

        p0 = p1 = transform.position;
        InitMovement();
    }

    void InitMovement()
    {
        p0 = p1;

        float width = Mathf.Max(0,
            bndCheck.camWidth - bndCheck.radius);

        float height = Mathf.Max(0,
            bndCheck.camHeight - bndCheck.radius);

        p1 = new Vector3(
            Random.Range(-width, width),
            Random.Range(-height, height),
            0
        );

        if (p0.x * p1.x > 0 && p0.y * p1.y > 0)
        {
            if (Mathf.Abs(p0.x) > Mathf.Abs(p0.y))
            {
                p1.x *= -1;
            }
            else
            {
                p1.y *= -1;
            }
        }

        timeStart = Time.time;
    }

    public override void Move()
    {
        float u = (Time.time - timeStart) / duration;

        if (u >= 1)
        {
            InitMovement();
            u = 0;
        }

        u = u - 0.15f * Mathf.Sin(u * 2 * Mathf.PI);

        transform.position = Vector3.Lerp(p0, p1, u);
    }

    void OnCollisionEnter(Collision coll)
    {
        if (defeated) return;

        ProjectileHero projectile =
            coll.gameObject.GetComponent<ProjectileHero>();

        if (projectile == null) return;

        // Disables the projectile before destroying it.
        // Reference: https://docs.unity3d.com/2021.3/Documentation/ScriptReference/GameObject.SetActive.html
        projectile.gameObject.SetActive(false);
        Destroy(projectile.gameObject);

        if (!bndCheck.isOnScreen) return;

        EnemyShield hitShield = null;

        // Finds which shield was hit by the projectile.
        // Reference: https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/collision/contacts
        if (coll.contactCount > 0)
        {
            hitShield = coll.GetContact(0)
                .thisCollider.GetComponent<EnemyShield>();
        }

        if (hitShield == null)
        {
            hitShield = thisShield;
        }

        hitShield.TakeDamage(projectileDamage);

        // Prevents the player from receiving points twice
        // when multiple projectiles hit the boss.
        // Reference: https://discussions.unity.com/t/best-way-to-handle-points-when-killing-enemies/794356
        if (!thisShield.isActive && !defeated)
        {
            defeated = true;

            // Awards points for defeating the boss.
            // Reference: https://discussions.unity.com/t/problem-trying-to-add-point-when-killing-enemy/757880
            GameStats.AddScore(score);
            Destroy(gameObject);
        }
    }
}