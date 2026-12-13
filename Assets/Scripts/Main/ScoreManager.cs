using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using DG.Tweening;
public class ScoreManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI EndScoreText;

    int currentScore, displayedScore;

    void Start()
    {
        ScoreText.text = displayedScore.ToString("D8"); 
        EndScoreText.text = displayedScore.ToString("D8");
    }

    public void AddScore(int Mod)
    {
        currentScore += Mod;
        EndScoreText.text = currentScore.ToString("D8");
        ScoreText.DOKill();
        DOTween.To(() => displayedScore, x =>
        {
            displayedScore = x;
            ScoreText.text = x.ToString("D8");
        }, currentScore, 0.3f).SetEase(Ease.OutQuad).SetTarget(ScoreText);

        ScoreText.transform.DOKill(true);
        ScoreText.transform.DOPunchScale(Vector3.one * 0.15f, 0.25f, 10, 0.7f).SetEase(Ease.OutExpo);
    }
    public void ResetScore()
    {
        currentScore = 0;
        displayedScore = 0;
        ScoreText.DOKill();
        ScoreText.transform.DOKill(true);
        ScoreText.text = displayedScore.ToString("D8");
    }
}
