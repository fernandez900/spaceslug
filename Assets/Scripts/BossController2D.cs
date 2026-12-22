using UnityEngine;
using UnityEngine.Events;

namespace SpaceSlug
{
    public class BossController2D : MonoBehaviour
    {
        [Header("Boss Stats")]
        public int maxHealth = 500;
        public float moveSpeed = 2f;
        public float enragedSpeedMultiplier = 1.6f;

        [Header("Attacks")]
        public GameObject bulletPrefab;
        public GameObject rocketPrefab;
        public Transform firePoint;
        public float attackInterval = 2.0f;

        [Header("Events")]
        public UnityEvent<int, int> onBossHealthChanged;
        public UnityEvent onBossDefeated;

        private int currentHealth;
        private float nextAttackTime;
        private bool isEnraged;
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

            // Move horizontally toward player at a safe distance
            float dx = targetPlayer.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 5f)
            {
                float speed = isEnraged ? moveSpeed * enragedSpeedMultiplier : moveSpeed;
                transform.Translate(Vector2.right * Mathf.Sign(dx) * speed * Time.deltaTime);
            }

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + (isEnraged ? attackInterval * 0.6f : attackInterval);
                PerformAttack();
            }
        }

        private void PerformAttack()
        {
            if (firePoint == null || targetPlayer == null) return;

            Vector2 baseDir = (targetPlayer.position - firePoint.position).normalized;
            if (!isEnraged)
            {
                // Phase 1: 3-way spread shot
                SpawnProjectile(bulletPrefab, baseDir, 15);
                SpawnProjectile(bulletPrefab, Quaternion.Euler(0, 0, 15) * baseDir, 15);
                SpawnProjectile(bulletPrefab, Quaternion.Euler(0, 0, -15) * baseDir, 15);
            }
            else
            {
                // Phase 2: Heavy rocket barrage
                GameObject prefab = rocketPrefab != null ? rocketPrefab : bulletPrefab;
                SpawnProjectile(prefab, baseDir, 30);
            }
        }

        private void SpawnProjectile(GameObject prefab, Vector2 dir, int damage)
        {
            if (prefab == null) return;
            GameObject obj = Instantiate(prefab, firePoint.position, Quaternion.identity);
            Projectile2D proj = obj.GetComponent<Projectile2D>();
            if (proj != null) proj.Launch(dir, damage);
        }

        public void TakeDamage(int amount)
        {
            currentHealth = Mathf.Max(0, currentHealth - amount);
            onBossHealthChanged?.Invoke(currentHealth, maxHealth);

            if (!isEnraged && currentHealth <= maxHealth / 2)
            {
                isEnraged = true;
            }

            if (currentHealth == 0)
            {
                onBossDefeated?.Invoke();
                Destroy(gameObject);
            }
        }
    }
}
