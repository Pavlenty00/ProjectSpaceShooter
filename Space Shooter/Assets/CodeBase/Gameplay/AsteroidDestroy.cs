using UnityEngine;
using Common;

namespace SpaceShooter
{
    public class AsteroidDestroy : Destructible
    {
        [SerializeField] private Destructible m_smallerAsteroidPrefab;
        [SerializeField] private int m_MinSmallAsteroid;
        [SerializeField] private int m_MaxSmallAsteroid;
        [SerializeField] private float m_FragmentForce;

        public void DestroyAsteroid()
        {
            int fragmetCount = Random.Range(m_MinSmallAsteroid, m_MaxSmallAsteroid + 1);

            for( int i = 0; i < fragmetCount; i++)
            {
                CreateFragment();
            }

            Destroy(gameObject);
        }

        private void CreateFragment()
        {
            Destructible fragment = Instantiate(m_smallerAsteroidPrefab, transform.position, Quaternion.identity);

            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            fragment.GetComponent<Rigidbody2D>().AddForce(randomDirection * m_FragmentForce);

            float torque = Random.Range(-50f, 50f);
            fragment.GetComponent<Rigidbody2D>().AddTorque(torque);
        }
    }
}