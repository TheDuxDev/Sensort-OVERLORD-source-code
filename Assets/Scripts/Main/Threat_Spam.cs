using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
public class Threat_Spam : Threat_Main
{
    [Header("Spam Settings")]
    public int amountOfSpam = 5;
    public float allowedSpamrate = 15f;
    public Key SpamKey = Key.Space;

    [Header("Spam UI")]
    public Slider Slider;
    public Image sliderFill;
    public TMP_Text counterText;
    public TMP_Text keyPromptText;
    public Color emptyColor = new Color(1f, 0.3f, 0.2f);
    public Color fullColor = new Color(0.3f, 1f, 0.4f);

    int points;
    float nexttimetofire;
    bool done;

    protected override void Start()
    {
        Slider.maxValue = amountOfSpam;
        Slider.value = 0;
        if (sliderFill) sliderFill.color = emptyColor;
        UpdateCounter();
        base.Start();
    }
    protected override void ApplyDifficulty(float d)
    {
        amountOfSpam += Mathf.RoundToInt(d * 5);
        base.ApplyDifficulty(d);
    }
    protected override void PersonalAttack()
    {
        if (done) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb[SpamKey].wasPressedThisFrame && Time.time >= nexttimetofire)
        {
            nexttimetofire = Time.time + 1f / allowedSpamrate;
            points++;
            OnPress();

            if (points >= amountOfSpam)
            {
                done = true;
                OnComplete();
            }
        }
    }

    void OnPress()
    {
        float t = (float)points / amountOfSpam;
        AudioSystem.Instance.PlaySpamPress();
        Slider.DOKill();
        Slider.DOValue(points, 0.1f).SetEase(Ease.OutQuad);
        if (sliderFill)
        {
            sliderFill.DOKill();
            sliderFill.DOColor(Color.Lerp(emptyColor, fullColor, t), 0.1f);
        }

        window.DOKill(true);
        window.DOPunchScale(Vector3.one * 0.04f, 0.12f, 8, 0.5f);

        Slider.transform.DOKill(true);
        Slider.transform.DOPunchScale(new Vector3(0.05f, 0.25f, 0f), 0.15f, 8, 0.6f);

        if (keyPromptText)
        {
            keyPromptText.transform.DOKill(true);
            keyPromptText.transform.DOPunchScale(Vector3.one * 0.35f, 0.15f, 6, 0.5f);
        }

        UpdateCounter();
        if (counterText)
        {
            counterText.transform.DOKill(true);
            counterText.transform.DOPunchScale(Vector3.one * 0.3f, 0.15f, 6, 0.5f);
        }

        FlashcanvasGroup.DOKill();
        FlashcanvasGroup.alpha = Mathf.Lerp(0.1f, 0.35f, t);
        FlashcanvasGroup.DOFade(0f, 0.15f);
    }

    void OnComplete()
    {
        if (counterText) counterText.text = "DONE!";
        if (sliderFill) sliderFill.DOColor(fullColor, 0.1f);

        Slider.transform.DOKill(true);
        Slider.transform.DOPunchScale(Vector3.one * 0.2f, 0.25f, 10, 0.8f);

        CloseWindow();
    }

    void UpdateCounter()
    {
        if (counterText) counterText.text = points + "/" + amountOfSpam;
    }
}
