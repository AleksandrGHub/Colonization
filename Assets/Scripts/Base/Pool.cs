using UnityEngine;
using UnityEngine.Pool;

public class Pool<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] private T[] _prefabs;
    [SerializeField] private int _poolCapacity;
    [SerializeField] private int _poolMaxSize;

    protected ObjectPool<T> PoolObjects;
    private int _minIndex = 0;

    private void Awake()
    {
        PoolObjects = new ObjectPool<T>(
            createFunc: () => InstantiateRandomPrefab(),
            actionOnGet: (prefab) => ActionOnGet(prefab),
            actionOnRelease: (prefab) => ActionOnRelease(prefab),
            actionOnDestroy: (prefab) => Destroy(prefab),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    public T Get()
    {
        return PoolObjects.Get();
    }

    public void Release(T prefab)
    {
        PoolObjects.Release(prefab);
    }

    protected virtual void ActionOnRelease(T prefab)
    {
        prefab.gameObject.SetActive(false);
    }

    private T InstantiateRandomPrefab()
    {
        return Instantiate(_prefabs[Random.Range(_minIndex, _prefabs.Length)]);
    }

    private void ActionOnGet(T prefab)
    {
        prefab.gameObject.SetActive(true);
    }
}