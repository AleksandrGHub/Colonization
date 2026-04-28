using UnityEngine;

public abstract class ResourceSpawner<T> : MonoBehaviour where T : MonoBehaviour
{
    protected abstract void Release(T prefab);

    protected abstract void Subscribe(T prefab);

    protected abstract void Unsubscribe(T prefab);

    protected void AssignObjectPosition(T prefab, Vector3 spawnPosition)
    {
        prefab.transform.position = spawnPosition;
    }
}