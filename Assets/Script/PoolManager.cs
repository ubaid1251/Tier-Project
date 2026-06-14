using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;

    [SerializeField]
    private MergeItem prefab;

    [SerializeField]
    private int startPoolSize = 30;

    [SerializeField]
    private Transform poolRoot;

    private Queue<MergeItem> pool = new();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < startPoolSize; i++)
        {
            MergeItem item = Instantiate(prefab, poolRoot);

            item.gameObject.SetActive(false);

            pool.Enqueue(item);
        }
    }

    public MergeItem Get()
    {
        if (pool.Count == 0)
            return null;

        MergeItem item = pool.Dequeue();

        item.gameObject.SetActive(true);

        return item;
    }

    public void Release(MergeItem item)
    {
        item.gameObject.SetActive(false);

        pool.Enqueue(item);
    }
}