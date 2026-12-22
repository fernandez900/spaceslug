using UnityEngine;
using UnityEngine.Events;

namespace SpaceSlug
{
    public class CharacterHealth : MonoBehaviour
    {
        [Header("Health & Lives")]
        public int maxHealth = 100;
        public int lives = 3;
        public float invulnerableDuration = 1.2f;

        [Header("Events")]
        public UnityEvent<int, int> onHealthChanged;
        public UnityEvent<int> onLivesChanged;
        public UnityEvent onPlayerDied;

        private int currentHealth;
        private float invulnerableUntil;
        private Vector3 respawnPosition;

        private void Awake()
        {
            currentHealth = maxHealth;
            respawnPosition = transform.position;
        }

        public void SetCheckpoint(Vector3 pos)
        {
            respawnPosition = pos;
        }

        public void TakeDamage(int amount)
        {
            if (Time.time < invulnerableUntil) return;

            currentHealth = Mathf.Max(0, currentHealth - amount);
            onHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth == 0)
            {
                HandleDeath();
            }
            else
            {
                invulnerableUntil = Time.time + invulnerableDuration;
            }
        }

        public void Heal(int amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            onHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private void HandleDeath()
        {
            lives--;
            onLivesChanged?.Invoke(lives);

            if (lives > 0)
            {
                currentHealth = maxHealth;
                transform.position = respawnPosition;
                invulnerableUntil = Time.time + invulnerableDuration;
                onHealthChanged?.Invoke(currentHealth, maxHealth);
            }
            else
            {
                onPlayerDied?.Invoke();
                gameObject.SetActive(false);
            }
        }
    }
}
