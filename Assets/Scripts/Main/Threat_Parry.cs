using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
public class Threat_Parry : Threat_Main
{
    public Key reactKey = Key.Space;
    public Vector2 waitRange = new Vector2(1f, 3f);
    public float reactWindow = 0.6f;

    public TMP_Text promptText;
    public Image reactBar;

    bool initialized, go, finished;
    float goTime, endTime;

    protected override void PersonalAttack()
    {
        if (finished) return;

        if (!initialized)
        {
            initialized = true;
            goTime = Time.time + Random.Range(waitRange.x, waitRange.y);
            promptText.text = "WAIT...";
            if (reactBar) reactBar.fillAmount = 0f;
        }

        bool pressed = Keyboard.current[reactKey].wasPressedThisFrame;

        if (!go)
        {
            if (pressed) { Fail("TOO EARLY"); return; }

            if (Time.time >= goTime)
            {
                go = true;
                endTime = Time.time + reactWindow;
                promptText.text = "NOW!!!";

                promptText.transform.localScale = Vector3.one * 1.4f;
                promptText.transform.DOScale(1f, 0.15f).SetEase(Ease.OutBack);

                FlashcanvasGroup.DOKill();
                FlashcanvasGroup.alpha = 0.4f;
                FlashcanvasGroup.DOFade(0f, 0.2f);
            }
        }
        else
        {
            if (reactBar) reactBar.fillAmount = Mathf.Clamp01((endTime - Time.time) / reactWindow);

            if (pressed)
            {
                finished = true;
                promptText.text = "NICE!";
                CloseWindow();
            }
            else if (Time.time >= endTime)
            {
                Fail("TOO SLOW");
            }
        }
    }

    void Fail(string reason)
    {
        finished = true;
        promptText.text = reason;
        if (reactBar) reactBar.fillAmount = 0f;
        window.DOPunchScale(Vector3.one * -0.06f, 0.25f, 12, 0.8f);
        timer = 0f;
    }
}
