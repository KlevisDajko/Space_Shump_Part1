using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyShield : MonoBehaviour
{
    [Header("Inscribed")]
    public float health = 10;

    private List<EnemyShield> protectors = new List<EnemyShield>();

    void Start()
    {
        if (transform.parent == null) return;

        EnemyShield parentShield =
            transform.parent.GetComponent<EnemyShield>();

        if (parentShield != null)
        {
            parentShield.AddProtector(this);
        }
    }

    public void AddProtector(EnemyShield shieldChild)
    {
        protectors.Add(shieldChild);
    }

    public bool isActive
    {
        get { return gameObject.activeInHierarchy; }
    }

    public float TakeDamage(float damage)
    {
        foreach (EnemyShield shield in protectors)
        {
            if (shield.isActive)
            {
                damage = shield.TakeDamage(damage);

                if (damage <= 0) return 0;
            }
        }

        health -= damage;

        if (health <= 0)
        {
            gameObject.SetActive(false);
            return -health;
        }

        return 0;
    }
}