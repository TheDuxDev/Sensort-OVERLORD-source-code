using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
public class Threat_Arrows : Threat_Main
{
   [Header("Arrow Settings")]
    public int sequenceLength = 8;

    [Header("Arrow UI")]
    public Image[] slots;
    public Image timerBar; 
    public Color pendingColor = Color.white;
    public Color currentColor = new Color(1f, 0.9f, 0.2f);
    public Color doneColor = new Color(0.3f, 1f, 0.4f);
    public Color failColor = new Color(1f, 0.25f, 0.2f);

    static readonly Key[] arrowKeys = { Key.LeftArrow, Key.UpArrow, Key.RightArrow, Key.DownArrow };
    static readonly float[] arrowAngles = { 90f, 0f, -90f, 180f };

    int[] sequence;
    int progress, length;
    bool done;

    protected override void Start()
    {
        length = Mathf.Min(sequenceLength, slots.Length);
        sequence = new int[length];

        int prev = -1;
        for (int i = 0; i < length; i++)
        {
            int n;
            do { n = Random.Range(0, 4); } while (n == prev);
            sequence[i] = prev = n;

            slots[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, arrowAngles[n]);
            slots[i].color = pendingColor;
        }

        for (int i = length; i < slots.Length; i++) slots[i].gameObject.SetActive(false);

        SetCurrent();
        base.Start();
    }

    protected override void PersonalAttack()
    {
        if (done) return;

        if (timerBar) timerBar.fillAmount = Mathf.Clamp01(timer / DeathDelay);

        var kb = Keyboard.current;
        if (kb == null) return;

        for (int i = 0; i < arrowKeys.Length; i++)
        {
            if (!kb[arrowKeys[i]].wasPressedThisFrame) continue;

            if (i == sequence[progress]) Correct();
            else Wrong();
            break;
        }
    }

    void Correct()
    {
        AudioSystem.Instance.PlayArrowCorrect();
        var s = slots[progress];
        s.DOKill();
        s.color = doneColor;
        s.transform.DOKill(true);
        s.transform.localScale = Vector3.one;
        s.transform.DOPunchScale(Vector3.one * 0.5f, 0.2f, 8, 0.6f);

        progress++;

        FlashcanvasGroup.DOKill();
        FlashcanvasGroup.alpha = Mathf.Lerp(0.08f, 0.3f, (float)progress / length);
        FlashcanvasGroup.DOFade(0f, 0.15f);

        if (progress >= length)
        {
            done = true;
            OnComplete();
            return;
        }

        SetCurrent();
    }

    void Wrong()
    {
        progress = 0;

        FlashcanvasGroup.DOKill();
        FlashcanvasGroup.alpha = 0.5f;
        FlashcanvasGroup.DOFade(0f, 0.3f);

        for (int i = 0; i < length; i++)
        {
            var s = slots[i];

            s.transform.DOKill(true);
            s.transform.localScale = Vector3.one;
            s.rectTransform.DOShakeAnchorPos(0.3f, 15f, 30, 90f, false, false);

            s.DOKill();
            s.color = failColor;
            s.DOColor(i == 0 ? currentColor : pendingColor, 0.3f);
        }

        slots[0].transform.DOScale(1.3f, 0.1f);
    }

    void SetCurrent()
    {
        slots[progress].color = currentColor;
        slots[progress].transform.DOKill(true);
        slots[progress].transform.DOScale(1.3f, 0.1f).SetEase(Ease.OutBack);
    }

    void OnComplete()
    {
        for (int i = 0; i < length; i++)
        {
            slots[i].transform.DOKill(true);
            slots[i].transform.DOPunchScale(Vector3.one * 0.4f, 0.25f, 8, 0.6f).SetDelay(i * 0.03f);
        }
        if (timerBar) timerBar.fillAmount = 0f;

        CloseWindow();
    }

    void OnDestroy()
    {
        window.DOKill();
        FlashcanvasGroup.DOKill();

        foreach (var s in slots)
        {
            if (!s) continue;
            s.DOKill();
            s.transform.DOKill();
            s.rectTransform.DOKill();
        }
    }
}
