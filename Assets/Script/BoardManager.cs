using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance;

    [SerializeField]
    private RectTransform boardRoot;

    public int width = 5;
    public int height = 5;

    private TileData[,] tiles;

    private MergeItem selected;

    private int score;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CreateBoard();

        LoadGame();

        InvokeRepeating(
            nameof(SpawnTier1),
            2f,
            2f);
    }

    void CreateBoard()
    {
        tiles = new TileData[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                tiles[x, y] = new TileData
                {
                    x = x,
                    y = y
                };
            }
        }
    }

    public void SelectItem(MergeItem item)
    {
        if (selected == null)
        {
            selected = item;
            return;
        }

        if (selected == item)
        {
            selected = null;
            return;
        }

        if (selected.Tier == item.Tier)
        {
            Merge(selected, item);
        }

        selected = null;
    }

    void Merge(MergeItem a, MergeItem b)
    {
        TileData tile = a.CurrentTile;

        int nextTier = Mathf.Min(a.Tier + 1, 4);

        ReleaseItem(a);
        ReleaseItem(b);

        SpawnItem(tile, nextTier);

        score += nextTier * 10;

        UIManager.Instance.UpdateScore(score);

        SaveGame();
    }

    void ReleaseItem(MergeItem item)
    {
        item.CurrentTile.OccupiedItem = null;

        PoolManager.Instance.Release(item);
    }

    void SpawnTier1()
    {
        List<TileData> empty = GetEmptyTiles();

        if (empty.Count == 0)
        {
            UIManager.Instance.ShowGameOver();
            CancelInvoke();
            return;
        }

        TileData tile =
            empty[Random.Range(0, empty.Count)];

        SpawnItem(tile, 1);

        SaveGame();
    }

    private void SpawnItem(TileData tile, int tier)
    {
        MergeItem item = PoolManager.Instance.Get();

        if (item == null)
            return;

        item.transform.SetParent(boardRoot, false);

        item.Initialize(this);
        item.Setup(tier);

        item.CurrentTile = tile;
        tile.OccupiedItem = item;

        RectTransform rect =
            item.GetComponent<RectTransform>();

        float cellSize = 120f;
        float startX = -240f;
        float startY = 240f;

        rect.anchoredPosition =
            new Vector2(
                startX + tile.x * cellSize,
                startY - tile.y * cellSize);

        item.PlayMergeEffect();
    }

    List<TileData> GetEmptyTiles()
    {
        List<TileData> list = new();

        foreach (TileData tile in tiles)
        {
            if (tile.IsEmpty)
                list.Add(tile);
        }

        return list;
    }

    void SaveGame()
    {
        SaveData data = new();

        data.score = score;

        foreach (TileData tile in tiles)
        {
            if (tile.IsEmpty)
                continue;

            data.items.Add(new ItemData
            {
                x = tile.x,
                y = tile.y,
                tier = tile.OccupiedItem.Tier
            });
        }

        SaveManager.Save(data);
    }

    void LoadGame()
    {
        SaveData data = SaveManager.Load();

        if (data == null)
            return;

        score = data.score;

        UIManager.Instance.UpdateScore(score);

        foreach (var item in data.items)
        {
            SpawnItem(
                tiles[item.x, item.y],
                item.tier);
        }
    }

    public void RestartGame()
    {
        SaveManager.DeleteSave();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}