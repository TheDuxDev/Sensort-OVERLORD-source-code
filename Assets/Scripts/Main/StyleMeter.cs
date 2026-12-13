using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.UI;
[System.Serializable]
public struct StyleLevel
{
    public string Name;
    public int PointsMin;

}
public class StyleMeter : MonoBehaviour
{
    [Header("Style Levels")]
    public StyleLevel[] Levels;
    [Header("Rank UI")]
    public TextMeshProUGUI lvlLabel;
    public Image FillerImage;
    [Header("Rank Change Effects")]
    public Transform FlashImage;
    public CanvasGroup FlashcanvasGroup;
    [Header("Style Decay")]
    public float DecayDelay = 0.1f;
    public float DecayRate = 150;
    public float MultiplierResetTime;

    float CurrentPoints;
    int CurrentRank = -1;
    int PreviousRank = -1;
    int Multiplier;

    float DecayTime;
    bool CanDecay;
Color labelBaseColor, fillBaseColor;

    void Awake()
    {
        labelBaseColor = lvlLabel.color;
        fillBaseColor = FillerImage.color;
    }
    public void AddPoints(int ActionPoints)
    {
        Debug.Log("added +"+ActionPoints);
        DecayTime = DecayDelay;
        CurrentPoints += ActionPoints;
    }
    public void UpdateMeter()
    {
        UpdateStyleBarUI();
        DecayPoints();
        UpdateDecayTimer();
    }
    public void ResetMeter()
    {
        CurrentPoints = 0f;
        CurrentRank = -1;
        PreviousRank = -1;
        DecayTime = 0f;
        CanDecay = false;

        FlashcanvasGroup.DOKill();
        FlashImage.DOKill();
        lvlLabel.transform.DOKill();

        FlashcanvasGroup.alpha = 0f;
        FlashImage.localScale = new Vector3(1, 0, 1);
        lvlLabel.transform.localScale = Vector3.one;

        lvlLabel.text = "";
        lvlLabel.color = labelBaseColor;
        FillerImage.color = fillBaseColor;
        FillerImage.fillAmount = 0f;
    }
    public void UpdateStyleBarUI()
    {
        if (Levels == null || Levels.Length == 0)
        {
            Debug.LogError("StyleMeter: No levels assigned!");
            return;
        }

        if (CurrentPoints <  Levels[0].PointsMin)
        {
            SetLevelToONE();
            CheckRankChange(0);
            FillerImage.fillAmount  = CurrentPoints * 100/Levels[0].PointsMin * 0.01f;
            return;
        }

        for (int i = 0; i < Levels.Length - 1; i++)
        {
            var Cur = CurrentPoints - Levels[i].PointsMin;
            var Dif = Levels[i+1].PointsMin - Levels[i].PointsMin;
            var Per = Cur * 100/Dif * 0.01f;

            if (CurrentPoints >= Levels[i].PointsMin && CurrentPoints <  Levels[i+1].PointsMin)
            {
                SetLevelVIS(Levels[i]);
                CheckRankChange(i);
                FillerImage.fillAmount = Per;
                return;
            }

        }

        var Max = Levels[Levels.Length -1].PointsMin +1000;
        if (CurrentPoints > Max)
        {
            CurrentPoints = Max;
        }

        var rainbow = Color.HSVToRGB(Mathf.Repeat(Time.time * 1f, 1f), 0.8f, 1f);
        lvlLabel.text = Levels[Levels.Length -1].Name;
        lvlLabel.color = rainbow;
        FillerImage.color = rainbow;

        CheckRankChange(Levels.Length -1);
        FillerImage.fillAmount = (CurrentPoints - Levels[Levels.Length - 1].PointsMin) / 1000f;
    }
    void SetLevelVIS(StyleLevel level)
    {
        lvlLabel.text = level.Name;
        lvlLabel.color = labelBaseColor;
        FillerImage.color = fillBaseColor;
    }
    void SetLevelToONE()
    {
        lvlLabel.text = "";
        FillerImage.color = fillBaseColor;
    }
    void CheckRankChange(int NewRank)
    {
        if (CurrentRank != NewRank)
        {
            PreviousRank = CurrentRank;
            CurrentRank = NewRank;

            if (PreviousRank != -1)
            {
                LevelChangeVisual();
            }
        }
    }
    void LevelChangeVisual()
    {
        AudioSystem.Instance.PlayRankUp();
        FlashcanvasGroup.DOKill();
        FlashImage.DOKill();

        FlashcanvasGroup.alpha = 1;
        FlashImage.localScale = new Vector3(1,0,1);

        FlashcanvasGroup.DOFade(0, 0.3f).SetEase(Ease.OutExpo);
        FlashImage.DOScaleY(2, 0.35f).SetEase(Ease.OutExpo);

        lvlLabel.transform.DOKill();
        lvlLabel.transform.localScale = Vector3.one;

        lvlLabel.transform.DOPunchScale(Vector3.one * 0.1f, 0.2f, 2, 0.1f)
            .SetEase(Ease.OutBack);
    }

    void DecayPoints()
    {
        if(!CanDecay)
            return;
        CurrentPoints = Mathf.Max(0f, CurrentPoints - DecayRate * Time.deltaTime);
    }
    void UpdateDecayTimer()
    {
        if (DecayTime >0){
            CanDecay = false;
            DecayTime -= Time.fixedDeltaTime;
        }
        else{
            CanDecay = true;
            DecayTime = 0;
        }
    }
}
