using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MergeItem : MonoBehaviour
{
    public int Tier;

    public TileData CurrentTile;

    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text tierText;
    [SerializeField] private Button button;

    private BoardManager board;

    public void Initialize(BoardManager boardManager)
    {
        board = boardManager;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnPressed);
    }

    public void Setup(int tier)
    {
        Tier = tier;

        tierText.text = "T" + tier;

        transform.localScale = Vector3.one;
    }

    void OnPressed()
    {
        board.SelectItem(this);
    }

    public void PlayMergeEffect()
    {
        transform.DOPunchScale(
            Vector3.one * .2f,
            .2f,
            5,
            .5f);
    }
}