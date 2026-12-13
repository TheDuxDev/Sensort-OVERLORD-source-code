using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Managers")]
    public KeyPressManager KeyPressManager;
    public ScoreManager ScoreManager;
    public ThreatSpawner ThreatSpawner;
    public StyleMeter StyleMeter;

    [Header("Game Screens")]
    public GameObject GameOverScreen;
    public GameObject MenuScreen;

    [Header("Health UI")]
    public Color FullColor;
    public Color EmptyColor;
    public Image[] Hearts;
    public int MaxHearts;

    [Header("Difficulty")]
    public int MaxDifficulty = 11;
    public Image DifficultyBg;
    public Color bgStart = new Color(1f, 0.2f, 0.1f, 0f);
    public Color bgEnd = new Color(1f, 0.15f, 0.05f, 0.45f);
    public float bgFadeTime = 2.5f;

    [Header("Big Flashes")]
    public CanvasGroup LevelFlash;
    public CanvasGroup DeathFlash;
    public float levelFreeze = 0.2f;
    public float maxLevelFreeze = 0.5f;

    public int Difficulty => difficulty;
    public float Difficulty01 => (difficulty - 1) / (float)(MaxDifficulty - 1);
    public bool AtMaxDifficulty => difficulty >= MaxDifficulty;
    public int Read_Health => Health;
    public bool Read_Gameover => gameover;
    public bool Read_Paused => paused;
    public bool Read_Frozen => Time.unscaledTime < frozenUntil;

    int Health;
    bool gameover;
    bool paused;
    bool canRestart = true;
    float frozenUntil;
    int difficulty = 1;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        gameover = true;
        Health = MaxHearts;
    }

    void Start()
    {
        SetDifficulty(1, false);
        UpdateHeartUI(Health);
    }

    public void SetPaused(bool value) => paused = value;
    public void Freeze(float seconds) => frozenUntil = Mathf.Max(frozenUntil, Time.unscaledTime + seconds);

    void Update()
    {
        if (gameover)
        {
            var kb = Keyboard.current;
            if (canRestart && kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
                ResetGame();
            return;
        }


        if (paused || Read_Frozen) return;

        StyleMeter.UpdateMeter();
        KeyPressManager.UpdateKeyManager();
    }

    void ResetGame()
    {
        gameover = false;
        paused = false;
        canRestart = true;
        frozenUntil = 0f;
        Health = MaxHearts;

        ThreatSpawner.FlashBg(false);
        GameOverScreen.transform.DOKill();
        GameOverScreen.transform.localScale = Vector3.one;
        GameOverScreen.SetActive(false);
        MenuScreen.SetActive(false);

        if (DeathFlash) { DeathFlash.DOKill(); DeathFlash.alpha = 0f; }
        if (LevelFlash) { LevelFlash.DOKill(); LevelFlash.alpha = 0f; }

        UpdateHeartUI(0);
        SetDifficulty(1, false);
        ScoreManager.ResetScore();
        StyleMeter.ResetMeter();
        KeyPressManager.ResetManager();
        ThreatSpawner.ResetSpawner();
    }

    public void AffectHealth(int Mod)
    {
        if (gameover) return;

        int oldHealth = Health;
        Health = Mathf.Clamp(Health + Mod, 0, MaxHearts);
        if (Health == oldHealth) return;

        if (Mod < 0)
        {
            Freeze(0.08f);
            AudioSystem.Instance.PlayHurt();
        }

        ThreatSpawner.FlashBg(false);
        UpdateHeartUI(oldHealth);
        if (Health <= 0) GameOver();
    }

    public void SetDifficulty(int level, bool fx = true)
    {
        level = Mathf.Clamp(level, 1, MaxDifficulty);
        if (fx && level == difficulty) return;
        difficulty = level;

        AudioSystem.Instance.PlayLevelUp();
        if (DifficultyBg)
        {
            Color target = Color.Lerp(bgStart, bgEnd, Difficulty01);
            DifficultyBg.DOKill();
            if (fx) DifficultyBg.DOColor(target, bgFadeTime).SetEase(Ease.InOutSine);
            else DifficultyBg.color = target;
        }

        if (!fx) return;

        Freeze(AtMaxDifficulty ? maxLevelFreeze : levelFreeze);
        Flash(LevelFlash, AtMaxDifficulty ? 1f : 0.7f, AtMaxDifficulty ? 0.6f : 0.4f);

    }

    void Flash(CanvasGroup cg, float alpha, float time)
    {
        if (!cg) return;
        cg.DOKill();
        cg.gameObject.SetActive(true);
        cg.alpha = alpha;
        cg.DOFade(0f, time).SetEase(Ease.OutExpo);
    }

    void UpdateHeartUI(int oldHealth)
    {
        for (int i = 0; i < Hearts.Length; i++)
        {
            bool wasFull = i < oldHealth;
            bool isFull = i < Health;

            Hearts[i].DOKill();
            Hearts[i].DOColor(isFull ? FullColor : EmptyColor, 0.15f);
            if (wasFull != isFull)
            {
                Hearts[i].transform.DOKill(true);
                float strength = isFull ? 0.3f : 0.5f;
                Hearts[i].transform.DOPunchScale(Vector3.one * strength, 0.3f, 8, 0.6f);
            }
        }
    }

    public void GameOver()
    {
        if (gameover) return;
        gameover = true;
        canRestart = false;
        AudioSystem.Instance.PlayGameOver();
        Flash(DeathFlash, 1f, 0.8f);
        ShowGameOverScreen();
    }

    void ShowGameOverScreen()
    {
        if (!gameover) return;

        GameOverScreen.SetActive(true);
        ThreatSpawner.FlashBg(true);

        GameOverScreen.transform.DOKill();
        GameOverScreen.transform.localScale = Vector3.one * 1.25f;
        GameOverScreen.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack);

        DOVirtual.DelayedCall(0.6f, () => canRestart = true);
    }
}
