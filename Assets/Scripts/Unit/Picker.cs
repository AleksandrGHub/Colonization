using UnityEngine;

public class Picker : MonoBehaviour
{
    public void Pick(Crystal crystal, Transform parent)
    {
        SetParent(crystal, parent);
        SetTransferPosition(crystal);
    }

    private void SetParent(Crystal crystal, Transform parent)
    {
        crystal.transform.SetParent(parent);
    }

    private void SetTransferPosition(Crystal crystal)
    {
        float xPosition = 0f;
        float yPosition = -0.6f;
        float zPosition = 0f;
        Vector3 transferPosition;
        transferPosition = new Vector3(xPosition, yPosition, zPosition);
        crystal.transform.localPosition = transferPosition;
    }
}