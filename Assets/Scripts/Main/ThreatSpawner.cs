using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
public class ThreatSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public Threat_Main[] threatPrefabs;
    public RectTransform spawnParent;
    public RectTransform spawnArea;
    public RectTransform keepClear;
    public CanvasGroup FlashcanvasGroup;
    public GameObject Background;

    public float keepClearPadding = 20f;

    [Header("Timing")]
    public Vector2 spawnInterval = new Vector2(8f, 14f);
    public float firstSpawnDelay = 5f;

    Threat_Main current;
    float nextSpawn;
    float NextDelay() =>
        Random.Range(spawnInterval.x, spawnInterval.y) * Mathf.Lerp(1f, 0.4f, GameManager.Instance.Difficulty01);
    void Start() => nextSpawn = Time.time + firstSpawnDelay;

    void Update()
    {
        if (GameManager.Instance.Read_Gameover) return;

        if (current != null) return;

        if (GameManager.Instance.Read_Paused)
        {
            FlashBg(false);
            GameManager.Instance.SetPaused(false);
            GameManager.Instance.KeyPressManager.ResetTimer();
            nextSpawn = Time.time + NextDelay();
            return;
        }

        if (Time.time >= nextSpawn) Spawn();
    }

    void Spawn()
    {
        FlashBg(true);
        var prefab = threatPrefabs[Random.Range(0, threatPrefabs.Length)];
        Vector2 half = new Vector2(prefab.window.sizeDelta.x, prefab.openHeight) * 0.5f;

        current = Instantiate(prefab, spawnParent);
        current.transform.localPosition = PickPosition(half);

        GameManager.Instance.SetPaused(true);
    }
    public void FlashBg(bool On)
    {
        Background.SetActive(On);
        FlashcanvasGroup.DOKill();
        FlashcanvasGroup.alpha = 1f;
        FlashcanvasGroup.DOFade(0f, 0.3f).SetEase(Ease.OutExpo);
    }

    Vector3 PickPosition(Vector2 half)
    {
        Rect area = GetLocalRect(spawnArea);
        Rect clear = GetLocalRect(keepClear);
        clear.xMin -= keepClearPadding; clear.xMax += keepClearPadding;
        clear.yMin -= keepClearPadding; clear.yMax += keepClearPadding;

        Vector2 pos = area.center;

        for (int i = 0; i < 30; i++)
        {
            pos = new Vector2(
                Random.Range(area.xMin + half.x, area.xMax - half.x),
                Random.Range(area.yMin + half.y, area.yMax - half.y));

            if (!new Rect(pos - half, half * 2f).Overlaps(clear)) return pos;
        }

        return pos;
    }

    public void ResetSpawner()
    {
        if (current != null) Destroy(current.gameObject);
        current = null;
        nextSpawn = Time.time + firstSpawnDelay;
    }

    Rect GetLocalRect(RectTransform rt)
    {
        Vector3[] c = new Vector3[4];
        rt.GetWorldCorners(c);
        Vector3 min = spawnParent.InverseTransformPoint(c[0]);
        Vector3 max = spawnParent.InverseTransformPoint(c[2]);
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }
}
