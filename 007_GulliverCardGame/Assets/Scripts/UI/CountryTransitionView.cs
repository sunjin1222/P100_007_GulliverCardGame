using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class CountryTransitionView : MonoBehaviour
{
    [SerializeField] private RectTransform transitionArea;
    [SerializeField] private Image tileTemplate;
    [SerializeField, Min(0f)] private float duration = 0.7f;
    [SerializeField, Range(0f, 1f)] private float tileOpacity = 0.25f;
    [SerializeField, Min(0f)] private float moveDistance = 80f;

    private readonly List<Image> tiles = new List<Image>();
    private int columns;
    private int rows;
    private float tileSize;

    public async UniTask PlayAsync(Image surface, Color targetColor, Func<bool> isPaused, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (duration <= 0f || transitionArea.rect.width <= 0f || transitionArea.rect.height <= 0f)
        {
            surface.color = targetColor;
            return;
        }

        Color startColor = surface.color;

        try
        {
            PrepareTiles();
            float elapsed = 0f;

            while (elapsed < duration)
            {
                await UniTask.WaitUntil(() => !isPaused(), cancellationToken: cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = progress * progress * (3f - 2f * progress);
                surface.color = Color.Lerp(startColor, targetColor, eased);
                RenderTiles(progress, targetColor);

                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                if (!isPaused()) elapsed += Time.unscaledDeltaTime;
            }

            surface.color = targetColor;
        }
        finally
        {
            foreach (Image tile in tiles)
            {
                if (tile != null) tile.gameObject.SetActive(false);
            }
        }
    }

    private void PrepareTiles()
    {
        tileSize = Mathf.Max(32f, tileTemplate.rectTransform.rect.width);
        columns = Mathf.CeilToInt(transitionArea.rect.width / tileSize);
        rows = Mathf.CeilToInt(transitionArea.rect.height / tileSize);
        int count = columns * rows;

        while (tiles.Count < count)
        {
            Image tile = Instantiate(tileTemplate, transitionArea, false);
            tile.gameObject.SetActive(false);
            tiles.Add(tile);
        }

        foreach (Image tile in tiles)
        {
            tile.gameObject.SetActive(false);
            tile.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            tile.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            tile.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            tile.rectTransform.sizeDelta = new Vector2(tileSize, tileSize);
        }
    }

    private void RenderTiles(float progress, Color targetColor)
    {
        const float delayPortion = 0.55f;
        int diagonals = Mathf.Max(1, columns + rows - 2);

        for (int i = 0; i < columns * rows; i++)
        {
            int column = i % columns;
            int row = i / columns;
            float delay = (column + row) / (float)diagonals * delayPortion;
            float local = Mathf.Clamp01((progress - delay) / (1f - delayPortion));
            float offset = (local - 0.5f) * moveDistance;
            Image tile = tiles[i];

            tile.gameObject.SetActive(local > 0f && local < 1f);
            tile.rectTransform.anchoredPosition = new Vector2(
                -transitionArea.rect.width * 0.5f + (column + 0.5f) * tileSize + offset,
                transitionArea.rect.height * 0.5f - (row + 0.5f) * tileSize - offset);

            Color color = targetColor;
            color.a = Mathf.Sin(local * Mathf.PI) * tileOpacity;
            tile.color = color;
        }
    }
}
