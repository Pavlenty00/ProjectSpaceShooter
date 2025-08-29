using UnityEngine;

namespace SpaceShooter
{
    public class PowerupBoostSpeed : Powerup
    {
        [SerializeField] private float m_SpeedMultiplier;
        [SerializeField] private float m_Duration;
        protected override void OnPickedUp(SpaceShip ship)
        {
            ship.ApplySpeedBoost(m_SpeedMultiplier, m_Duration);
        }
    }
}