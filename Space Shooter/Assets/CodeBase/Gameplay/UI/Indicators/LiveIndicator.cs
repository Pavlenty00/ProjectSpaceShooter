using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class LiveIndicator : MonoBehaviour
    {
        [SerializeField] private TMP_Text m_Text;
        [SerializeField] private Image m_Icon;

        private int lastLives;

        private void Start()
        {
            m_Icon.sprite = Player.Instance.ActiveShip.PreviewImage;
        }

        private void Update()
        {
            int Lives = Player.Instance.NumLives;

            if(lastLives != Lives)
            {
                m_Text.text = Lives.ToString();
                lastLives = Lives;
            }
        }
    }
}