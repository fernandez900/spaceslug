using UnityEngine;

namespace SpaceSlug
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 7f;
        public float jumpForce = 14f;
        public Transform groundCheck;
        public float groundCheckRadius = 0.2f;
        public LayerMask groundLayer;

        [Header("Combat")]
        public WeaponSystem weaponSystem;
        public GameObject grenadePrefab;
        public Transform firePoint;

        private Rigidbody2D rb;
        private bool isGrounded;
        private float horizontalInput;
        private bool facingRight = true;

        // Mobile UI input hooks
        public float MobileHorizontal { get; set; }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            float kb = Input.GetAxisRaw("Horizontal");
            horizontalInput = Mathf.Abs(MobileHorizontal) > 0.01f ? MobileHorizontal : kb;

            if (horizontalInput > 0.01f && !facingRight) Flip();
            else if (horizontalInput < -0.01f && facingRight) Flip();

            if (Input.GetButtonDown("Jump")) Jump();
            if (Input.GetButton("Fire1")) Shoot();
            if (Input.GetKeyDown(KeyCode.G)) ThrowGrenade();
        }

        private void FixedUpdate()
        {
            if (groundCheck != null)
            {
                isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
            }
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        }

        public void Jump()
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }

        public void Shoot()
        {
            if (weaponSystem != null && firePoint != null)
            {
                Vector2 dir = facingRight ? Vector2.right : Vector2.left;
                weaponSystem.TryFire(firePoint.position, dir);
            }
        }

        public void ThrowGrenade()
        {
            if (grenadePrefab != null && firePoint != null)
            {
                GameObject g = Instantiate(grenadePrefab, firePoint.position, Quaternion.identity);
                Rigidbody2D grb = g.GetComponent<Rigidbody2D>();
                if (grb != null)
                {
                    float dirX = facingRight ? 1f : -1f;
                    grb.linearVelocity = new Vector2(dirX * 8f, 7f);
                }
            }
        }

        private void Flip()
        {
            facingRight = !facingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
