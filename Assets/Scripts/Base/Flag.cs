using UnityEngine;

public class Flag : MonoBehaviour
{
    public bool IsInstall { get; private set; }

    private void Awake()
    {
        SetIsInstall(false);
    }

    public void SetIsInstall(bool value)
    {
        IsInstall = value;
    }
}