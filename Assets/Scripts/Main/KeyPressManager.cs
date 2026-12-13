using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
public class KeyPressManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI KeyText;
    public TextMeshProUGUI[] KeyQueueText;
    public RectTransform TimerBar;
    public Image TimerBarImage;

    [Header("Settings")]
    public int QueueSize = 6;
    public bool wrongKeyCostsHealth = false;
    public int keysPerLevel = 12;
    [Header("Timer Settings")]
    public float timerStart = 2f;
    public float timerMin = 0.6f;
    public float speedUpAmount = 0.1f;
    public int keysPerSpeedUp = 5;

    [Header("FX")]
    public Color correctColor = new Color(0.3f, 1f, 0.4f);
    public Color missColor = new Color(1f, 0.25f, 0.2f);
    public Color barFullColor = new Color(0.3f, 1f, 0.4f);
    public Color barLowColor = new Color(1f, 0.25f, 0.2f);
    [Range(0f, 1f)] public float lowThreshold = 0.25f;
    [Range(0f, 1f)] public float queueMinAlpha = 0.35f;

    public Key TargetKey => keyQueue.Count > 0 ? keyQueue.Peek() : Key.None;
    public event System.Action<Key> OnCorrectKey;

    readonly Queue<Key> keyQueue = new Queue<Key>();
    Key lastEnqueued = Key.None;
    float currentTimer, timer, barFullWidth;
    int totalCorrect;
    bool justRefilled;
    Color keyBaseColor;

    void Start()
    {
        barFullWidth = TimerBar.sizeDelta.x;
        keyBaseColor = KeyText.color;
        ResetManager();
    }

    void OnDestroy()
    {
        KeyText.DOKill();
        KeyText.transform.DOKill();
        TimerBar.DOKill();
        foreach (var t in KeyQueueText) if (t) t.transform.DOKill();
    }

    public void UpdateKeyManager()
    {
        if (GameManager.Instance.Read_Gameover) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        TickTimer();

        if (kb[TargetKey].wasPressedThisFrame) OnCorrect();
        else if (PressedWrongLetter(kb)) OnWrong();

        UpdateBar();
    }
    public void ResetTimer()
    {
        timer = currentTimer;
        UpdateBar();
    }
    void TickTimer()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (GameManager.Instance.Read_Health > 0)
        {
            GameManager.Instance.AffectHealth(-1);
            Advance();
            PlayMissFx();
        }
    }

    void OnCorrect()
    {
        Key pressed = Advance();

        GameManager.Instance.ScoreManager.AddScore(125);
        GameManager.Instance.StyleMeter.AddPoints(125);
        OnCorrectKey?.Invoke(pressed);
        AudioSystem.Instance.PlayCorrect();

        totalCorrect++;
        if (totalCorrect % keysPerSpeedUp == 0) SpeedUpTimer();
        int level = Mathf.Min(GameManager.Instance.MaxDifficulty, 1 + totalCorrect / keysPerLevel);
        if (level != GameManager.Instance.Difficulty) LevelUp(level);

        PlayCorrectFx();
    }
    void LevelUp(int level)
    {
        GameManager.Instance.SetDifficulty(level);

        TimerBar.DOKill(true);
        TimerBar.DOPunchScale(new Vector3(0f, 0.6f, 0f), 0.3f, 8, 0.7f);
    }
    void OnWrong()
    {
        if ((wrongKeyCostsHealth || GameManager.Instance.AtMaxDifficulty) && GameManager.Instance.Read_Health > 0)
            GameManager.Instance.AffectHealth(-1);

        AudioSystem.Instance.PlayWrong();
        KeyText.transform.DOKill(true);
        KeyText.rectTransform.DOShakeAnchorPos(0.25f, 12f, 30, 90f, false, false);
        FlashKeyColor(missColor);
    }

    void SpeedUpTimer()
    {
        currentTimer = Mathf.Max(timerMin, currentTimer - speedUpAmount);

        TimerBar.DOKill(true);
        TimerBar.DOPunchScale(new Vector3(0f, 0.6f, 0f), 0.3f, 8, 0.7f);
    }
    public void ResetManager()
    {
        KeyText.DOKill();
        KeyText.transform.DOKill();
        KeyText.rectTransform.DOKill();
        KeyText.transform.localScale = Vector3.one;
        KeyText.transform.localRotation = Quaternion.identity;
        KeyText.color = keyBaseColor;

        foreach (var t in KeyQueueText)
        {
            t.transform.DOKill();
            t.transform.localScale = Vector3.one;
            t.transform.localRotation = Quaternion.identity;
        }

        TimerBar.DOKill();
        TimerBar.localScale = Vector3.one;

        currentTimer = timerStart;
        timer = currentTimer;
        totalCorrect = 0;
        justRefilled = false;
        lastEnqueued = Key.None;

        keyQueue.Clear();
        for (int i = 0; i < QueueSize; i++) keyQueue.Enqueue(RandomKey());
        RefreshUI();
        UpdateBar();
    }
    Key Advance()
    {
        Key removed = keyQueue.Dequeue();
        timer = currentTimer;

        if (keyQueue.Count == 0) Refill();
        else RefreshUI();

        return removed;
    }

    void Refill()
    {
        justRefilled = true;

        for (int i = 0; i < QueueSize; i++) keyQueue.Enqueue(RandomKey());
        RefreshUI();

        PopIn(KeyText.transform, 0f);
        for (int i = 0; i < KeyQueueText.Length; i++)
            PopIn(KeyQueueText[i].transform, 0.05f + i * 0.05f);
    }

    void PopIn(Transform t, float delay)
    {
        t.DOKill(true);
        t.localScale = Vector3.zero;
        t.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetDelay(delay);
    }
    void Pop(Transform t, float scale, float rotation, float delay = 0f)
    {
        float dir = Random.value < 0.5f ? -1f : 1f;
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * scale, 0.25f, 10, 0.7f).SetEase(Ease.OutExpo).SetDelay(delay);
        t.DOPunchRotation(new Vector3(0f, 0f, rotation * dir), 0.25f, 10, 0.7f).SetEase(Ease.OutExpo).SetDelay(delay);
    }
    Key RandomKey()
    {
        Key k;
        do { k = (Key)Random.Range((int)Key.A, (int)Key.Z + 1); }
        while (k == lastEnqueued);
        lastEnqueued = k;
        return k;
    }

    bool PressedWrongLetter(Keyboard kb)
    {
        for (Key k = Key.A; k <= Key.Z; k++)
            if (kb[k].wasPressedThisFrame) return true;
        return false;
    }

    void RefreshUI()
    {
        KeyText.text = TargetKey.ToString();

        int i = 0;
        foreach (Key k in keyQueue)
        {
            if (i >= KeyQueueText.Length) break;
            KeyQueueText[i].text = k.ToString();
            i++;
        }
        for (; i < KeyQueueText.Length; i++) KeyQueueText[i].text = "";

        for (int j = 0; j < KeyQueueText.Length; j++)
        {
            float a = Mathf.Lerp(1f, queueMinAlpha, (float)j / Mathf.Max(1, KeyQueueText.Length - 1));
            var c = KeyQueueText[j].color;
            c.a = a;
            KeyQueueText[j].color = c;
        }
    }

    void UpdateBar()
    {
        float t = Mathf.Clamp01(timer / currentTimer);
        float w = Mathf.Lerp(TimerBar.sizeDelta.x, barFullWidth * t, 1f - Mathf.Exp(-25f * Time.deltaTime));
        TimerBar.sizeDelta = new Vector2(w, TimerBar.sizeDelta.y);
        if (!TimerBarImage) return;

        Color c = Color.Lerp(barLowColor, barFullColor, t);
        if (t < lowThreshold)
            c = Color.Lerp(c, Color.white, Mathf.PingPong(Time.time * 8f, 1f) * 0.5f);
        TimerBarImage.color = c;
    }

    void PlayCorrectFx()
    {
        FlashKeyColor(correctColor);

        if (justRefilled) { justRefilled = false; return; }

        Pop(KeyText.transform, 0.3f, 6f);
        for (int i = 0; i < keyQueue.Count && i < KeyQueueText.Length; i++)
            Pop(KeyQueueText[i].transform, 0.15f, 3f, i * 0.03f);
    }

    void PlayMissFx()
    {
        KeyText.transform.DOKill(true);
        KeyText.rectTransform.DOShakeAnchorPos(0.35f, 20f, 35, 90f, false, false);
        FlashKeyColor(missColor);

        TimerBar.DOKill(true);
        TimerBar.DOPunchScale(new Vector3(0.1f, 0.5f, 0f), 0.3f, 8, 0.7f);

        if (justRefilled) { justRefilled = false; return; }

        for (int i = 0; i < keyQueue.Count && i < KeyQueueText.Length; i++)
            Pop(KeyQueueText[i].transform, 0.1f, 2f, i * 0.03f);
    }
    
    void FlashKeyColor(Color flash)
    {
        KeyText.DOKill();
        KeyText.color = flash;
        DOTween.To(() => KeyText.color, x => KeyText.color = x, keyBaseColor, 0.3f).SetTarget(KeyText);
    }
}
