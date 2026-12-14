
using UnityEngine;

public class Enemy_3 : Enemy
{
    [Header("Enemy_3 Inscribed Fields")]
    public float lifeTime = 5;
    public Vector2 midpointYRange = new Vector2(1.5f, 3);
    public bool drawDebugInfo = false;

    [Header("Enemy_3 Private Fields")]
    [SerializeField] private Vector3[] points;
    [SerializeField] private float birthTime;

    void Start()
    {
        points = new Vector3[3];

        points[0] = pos;

        float xMin = -bndCheck.camWidth + bndCheck.radius;
        float xMax = bndCheck.camWidth - bndCheck.radius;

        points[1] = Vector3.zero;
        points[1].x = Random.Range(xMin, xMax);

        float midYMult = Random.Range(
            midpointYRange.x, midpointYRange.y);

        points[1].y = -bndCheck.camHeight * midYMult;

        points[2] = Vector3.zero;
        points[2].y = pos.y;
        points[2].x = Random.Range(xMin, xMax);

        birthTime = Time.time;

        if (drawDebugInfo)
        {
            DrawDebug();
        }
    }

    public override void Move()
    {
        float u = (Time.time - birthTime) / lifeTime;

        if (u > 1)
        {
            Destroy(gameObject);
            return;
        }

        transform.rotation = Quaternion.Euler(u * 180, 0, 0);

        u = u - 0.1f * Mathf.Sin(u * Mathf.PI * 2);

        pos = Utils.Bezier(u, points);
    }

    // Draws debug lines to visualize the enemy's movement path.
    // Reference: https://www.youtube.com/watch?v=USwrSUpIgLI
    void DrawDebug()
    {
        Debug.DrawLine(points[0], points[1],
            Color.cyan, lifeTime);

        Debug.DrawLine(points[1], points[2],
            Color.yellow, lifeTime);

        Vector3 previous = points[0];

        for (int i = 1; i <= 20; i++)
        {
            float u = i / 20f;
            Vector3 current = Utils.Bezier(u, points);

            Debug.DrawLine(previous, current,
                Color.Lerp(Color.cyan, Color.yellow, u),
                lifeTime);

            previous = current;
        }
    }
}
