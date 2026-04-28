using UnityEngine;

public class ObjectsSpawner<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] private T _prefab;
    [SerializeField] private float _yOffset;

    public T Spawn(Vector3 position)
    {
        return Instantiate(_prefab, new Vector3(position.x, position.y + _yOffset, position.z), Quaternion.identity);
    }
}