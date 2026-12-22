using UnityEngine;

namespace SpaceSlug
{
    public class Projectile2D : MonoBehaviour
    {
        public float speed = 18f;
        public float lifeTime = 2.5f;
        private int damage = 15;
        private Vector2 moveDir = Vector2.right;

        public void Launch(Vector2 direction, int dmg)
        {
            moveDir = direction.normalized;
            damage = dmg;
            Destroy(gameObject, lifeTime);
        }

        private void Update()
        {
            transform.Translate(moveDir * speed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            EnemyAI2D enemy = other.GetComponent<EnemyAI2D>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (!other.isTrigger && !other.CompareTag("Player"))
            {
                Destroy(gameObject);
            }
        }
    }
}
