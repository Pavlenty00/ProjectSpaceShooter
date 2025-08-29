using UnityEngine;

namespace SpaceShooter
{
    public class HomingBullet : MonoBehaviour
    {
        [SerializeField] private Transform m_target;

        [SerializeField] private float speed = 10f;

        [SerializeField] private float rotationSpeed = 180f;

        private Rigidbody2D rb;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (!m_target || !rb)
                return;

            Vector2 directionToTarget = m_target.position - transform.position;

            if (directionToTarget.sqrMagnitude <= Mathf.Epsilon)
                return;

            float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

            rb.velocity = transform.right * speed;
        }
    }
}