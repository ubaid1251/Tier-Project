using UnityEngine;

[System.Serializable]
public class TileData
{
    public int x;
    public int y;

    public MergeItem OccupiedItem;

    public bool IsEmpty => OccupiedItem == null;
}