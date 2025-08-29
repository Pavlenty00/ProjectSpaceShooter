using UnityEngine;
using Common;

namespace SpaceShooter
{
    public class CollisionDamageApplicator : MonoBehaviour
    {
        public static string IgnoreTag = "WorldBoundary";

        [SerializeField] private float m_VelocityDamageModifier;

        [SerializeField] private float m_DamageConstant;

        [SerializeField] private GameObject m_ExplosionPrefab;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.transform.tag == IgnoreTag) return;

            var destructible = transform.root.GetComponent<Destructible>();

            if(destructible != null)
            {
                destructible.ApplyDamage( (int)m_DamageConstant + (int)(m_VelocityDamageModifier * collision.relativeVelocity.magnitude) );

                CreateExplosionEffect();
            }
        }

        private void CreateExplosionEffect()
        {
            GameObject explosion = Instantiate(m_ExplosionPrefab, transform.position, Quaternion.identity);

            Destroy(explosion, 2f);

        }
    }
}