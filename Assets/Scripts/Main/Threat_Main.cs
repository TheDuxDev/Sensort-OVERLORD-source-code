using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
public class Threat_Main : MonoBehaviour
{
    [Header("Main Settings")]
    public float DeathDelay = 10f;
    public bool UseableUI = false;
    [Header("UI")]
    public RectTransform window;
    public CanvasGroup windowGroup;
    public CanvasGroup FlashcanvasGroup;
    public float openHeight = 300f;
    public float openDuration = 0.45f;
    [Header("Urgency")]
    [Range(0f, 1f)] public float urgencyThreshold = 0.3f;
    public float shakeStrength = 6f;
    bool timerOn, dead, urgent, closing;
    protected float timer;
    Vector2 basePos;
    float baseWidth;
    protected virtual void Awake() => ApplyDifficulty(GameManager.Instance.Difficulty01);
    protected virtual void ApplyDifficulty(float d)
    {
        DeathDelay *= Mathf.Lerp(1f, 0.6f, d);
    }
    protected virtual void Start()
    {
        basePos = window.anchoredPosition;
        baseWidth = window.sizeDelta.x;
        Open();
    }
    void Open()
    {
        window.sizeDelta = new Vector2(baseWidth, 4f);
        window.localScale = new Vector3(0.1f, 1f, 1f);
        windowGroup.alpha = 0f;
        AudioSystem.Instance.PlayThreatOpen();
        FlashcanvasGroup.DOKill();
        FlashcanvasGroup.alpha = 0.8f;
        FlashcanvasGroup.DOFade(0f, 0.25f).SetEase(Ease.OutQuad);

        Sequence seq = DOTween.Sequence().SetTarget(window);
        seq.Append(windowGroup.DOFade(1f, 0.08f));
        seq.Join(window.DOScale(Vector3.one, 0.15f).SetEase(Ease.OutExpo));
        seq.Append(window.DOSizeDelta(new Vector2(baseWidth, openHeight), openDuration)
                        .SetEase(Ease.OutBack, 1.4f));
        seq.OnComplete(StartTimer);
    }

    void StartTimer()
    {
        timer = DeathDelay;
        timerOn = true;
    }

    void Update()
    {
        if (!timerOn || dead || closing || UseableUI) return;
        if (GameManager.Instance.Read_Gameover) return;

        timer -= Time.deltaTime;
        PersonalAttack();

        if (!urgent && timer / DeathDelay <= urgencyThreshold)
            StartUrgency();

        if (timer <= 0f)
        {
            dead = true;
            OnDeath();
        }
    }

    void StartUrgency()
    {
        urgent = true;

        window.DOShakeAnchorPos(0.5f, shakeStrength, 25, 90f, false, false)
            .SetLoops(-1)
            .SetTarget(window);

        FlashcanvasGroup.DOKill();
        FlashcanvasGroup.alpha = 0f;
        FlashcanvasGroup.DOFade(0.25f, 0.4f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
    }

    protected void CloseWindow()
    {
        if (closing) return;
        closing = true;
        timerOn = false;

        window.DOKill();
        FlashcanvasGroup.DOKill();
        window.anchoredPosition = basePos;
        AudioSystem.Instance.PlayThreatClose();
        FlashcanvasGroup.alpha = 0.6f;
        FlashcanvasGroup.DOFade(0f, 0.3f).SetEase(Ease.OutExpo);

        Sequence seq = DOTween.Sequence().SetTarget(window);
        seq.Append(window.DOScale(1.05f, 0.07f).SetEase(Ease.OutQuad));
        seq.Append(window.DOSizeDelta(new Vector2(baseWidth, 4f), 0.22f)
                        .SetEase(Ease.InBack, 1.2f));
        seq.Append(window.DOScale(new Vector3(0f, 1f, 1f), 0.15f).SetEase(Ease.InExpo));
        seq.Join(windowGroup.DOFade(0f, 0.15f));
        seq.OnComplete(() => Destroy(gameObject));
    }

    void OnDestroy()
    {
        window.DOKill();
        FlashcanvasGroup.DOKill();
    }

    protected virtual void PersonalAttack() { }

    protected virtual void OnDeath()
    {
        GameManager.Instance.GameOver();
        CloseWindow();
    }
}
