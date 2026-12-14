
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoundsCheck))]
public class Enemy : MonoBehaviour {

    [Header("Inscribed")]
    public float speed = 10f;
    public float fireRate = 0.3f;
    public float health = 10;
    public int score = 100;

    protected BoundsCheck bndCheck;

    void Awake() {
        bndCheck = GetComponent<BoundsCheck>();
    }

    public Vector3 pos {
        get {
            return this.transform.position;
        }
        set {
            this.transform.position = value;
        }
    }

    void Update() {
        Move();

        // Destroy enemies that leave the bottom of the screen
        if (bndCheck.LocIs(BoundsCheck.eScreenLocs.offDown)) {
            Destroy(gameObject);
        }
    }

    public virtual void Move() {
        Vector3 tempPos = pos;
        tempPos.y -= speed * Time.deltaTime;
        pos = tempPos;
    }

    void OnCollisionEnter(Collision coll)
{
    GameObject otherGO = coll.gameObject;

    if (otherGO.GetComponent<ProjectileHero>() != null)
    {
        // Add points to the player's score when an enemy is destroyed.
        // Reference: https://discussions.unity.com/t/problem-trying-to-add-point-when-killing-enemy/757880
        GameStats.AddScore(score);

        Destroy(otherGO);
        Destroy(gameObject);
    }
}

}
