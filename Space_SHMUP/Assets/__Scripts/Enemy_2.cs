using UnityEngine;

public class Enemy_2 : Enemy
{
    [Header("Enemy_2 Inscribed Fields")]
    public float lifeTime = 10f;
    public float sinEccentricity = 0.6f;

    // Creates the animation curve through code instead of the Inspector.
    // Reference: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/keyframe
    public AnimationCurve rotCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(0.1f, 0f, 0f, 0f),
        new Keyframe(0.4f, 0.5f, 0f, 0f),
        new Keyframe(0.6f, 0.5f, 0f, 0f),
        new Keyframe(0.9f, 1f, 0f, 0f),
        new Keyframe(1f, 1f, 0f, 0f)
    );

    private float birthTime;
    private Vector3 p0, p1;
    private Quaternion baseRotation;

    void Start()
    {
        p0 = Vector3.zero;
        p0.x = -bndCheck.camWidth - bndCheck.radius;
        p0.y = Random.Range(-bndCheck.camHeight,
                            bndCheck.camHeight);

        p1 = Vector3.zero;
        p1.x = bndCheck.camWidth + bndCheck.radius;
        p1.y = Random.Range(-bndCheck.camHeight,
                            bndCheck.camHeight);

        if (Random.value > 0.5f)
        {
            p0.x *= -1;
            p1.x *= -1;
        }

        birthTime = Time.time;

        transform.position = p0;
        transform.LookAt(p1, Vector3.back);
        baseRotation = transform.rotation;
    }

    public override void Move()
    {
        float u = (Time.time - birthTime) / lifeTime;

        if (u > 1)
        {
            Destroy(gameObject);
            return;
        }

        float shipRot = rotCurve.Evaluate(u) * 360f;

        transform.rotation = baseRotation *
            Quaternion.Euler(-shipRot, 0, 0);

        u += sinEccentricity * Mathf.Sin(u * Mathf.PI * 2);
        // Uses Unity's built-in interpolation function to move the enemy.
        // Reference: https://www.youtube.com/watch?v=WNoizdtEPA4
        pos = Vector3.LerpUnclamped(p0, p1, u);
    }
}