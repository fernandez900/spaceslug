using UnityEngine;

namespace SpaceSlug
{
    public class EnemyAI2D : MonoBehaviour
    {
        public int maxHealth = 60;
        public float patrolSpeed = 2.5f;
        public float detectionRange = 10f;
        public float fireInterval = 1.5f;
        public GameObject enemyBulletPrefab;
        public Transform firePoint;

        private int currentHealth;
        private float nextFireTime;
        private Transform targetPlayer;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        private void Update()
        {
            if (targetPlayer == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) targetPlayer = p.transform;
                return;
            }

            float dist = Vector2.Distance(transform.position, targetPlayer.position);
            if (dist <= detectionRange && Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + fireInterval;
                if (enemyBulletPrefab != null && firePoint != null)
                {
                    Vector2 dir = (targetPlayer.position - firePoint.position).normalized;
                    GameObject b = Instantiate(enemyBulletPrefab, firePoint.position, Quaternion.identity);
                    Projectile2D p = b.GetComponent<Projectile2D>();
                    if (p != null) p.Launch(dir, 10);
                }
            }
        }

        public void TakeDamage(int amount)
        {
            currentHealth -= amount;
            if (currentHealth <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
