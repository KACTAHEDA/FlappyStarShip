using TMPro;
using UnityEngine;

public class ScoreView : MonoBehaviour
{
    [SerializeField] private TMP_Text _score;

    public void ShowChangedScore(int score)
    {
       _score.text = score.ToString();
    }
}
