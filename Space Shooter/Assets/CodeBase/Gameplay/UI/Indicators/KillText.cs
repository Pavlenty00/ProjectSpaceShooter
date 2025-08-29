using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class KillText : MonoBehaviour
    {
        [SerializeField] private TMP_Text m_Text;

        private int lastNumKills;

        private void Update()
        {
            int numKills = Player.Instance.NumKills;

            if(lastNumKills != numKills)
            {
                m_Text.text = "Kills : " + numKills.ToString();
                lastNumKills = numKills;
            }
        }
    }
}