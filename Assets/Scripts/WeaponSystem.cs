using UnityEngine;

namespace SpaceSlug
{
    public enum WeaponType
    {
        Pistol,
        HeavyMachineGun,
        RocketLauncher
    }

    public class WeaponSystem : MonoBehaviour
    {
        public WeaponType currentWeapon = WeaponType.Pistol;
        public GameObject bulletPrefab;
        public GameObject rocketPrefab;

        public float pistolCooldown = 0.25f;
        public float hmgCooldown = 0.09f;
        public float rocketCooldown = 0.65f;

        private float nextFireTime;

        public void TryFire(Vector3 spawnPos, Vector2 direction)
        {
            if (Time.time < nextFireTime) return;

            float cooldown = currentWeapon switch
            {
                WeaponType.HeavyMachineGun => hmgCooldown,
                WeaponType.RocketLauncher => rocketCooldown,
                _ => pistolCooldown
            };
            nextFireTime = Time.time + cooldown;

            GameObject prefab = currentWeapon == WeaponType.RocketLauncher && rocketPrefab != null
                ? rocketPrefab
                : bulletPrefab;

            if (prefab == null) return;

            GameObject proj = Instantiate(prefab, spawnPos, Quaternion.identity);
            Projectile2D p = proj.GetComponent<Projectile2D>();
            if (p != null)
            {
                int dmg = currentWeapon == WeaponType.RocketLauncher ? 50 : 15;
                p.Launch(direction, dmg);
            }
        }
    }
}
