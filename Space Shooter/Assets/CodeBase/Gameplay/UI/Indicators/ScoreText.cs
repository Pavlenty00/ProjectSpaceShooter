using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class ScoreText : MonoBehaviour
    {
        [SerializeField] private TMP_Text m_Text;

        private int lastScoreText;

        private void Update()
        {
            int Score = Player.Instance.Score;

            if(lastScoreText != Score)
            {
                m_Text.text = "Score : " + Score.ToString();
                lastScoreText = Score;
            }
        }
    }
}