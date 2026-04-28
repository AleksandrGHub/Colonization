using UnityEngine;

public class Buyer : MonoBehaviour
{
    [SerializeField] private ScoreCounter _scoreCounter;

    public void Buy(int cost)
    {
        if (cost >= 0)
        {
            _scoreCounter.Decrease(cost);
            _scoreCounter.InvokeChangedEvent();
        }
    }
}