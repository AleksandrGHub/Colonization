using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Viewer : MonoBehaviour
{
    [SerializeField] private Transform _canvasTransform;
    [SerializeField] private int _fontSize;
    [SerializeField] private Color _color;
    [SerializeField] private TextAlignmentOptions _textAlignment;
    [SerializeField] private int _offsetXPosition;
    [SerializeField] private int _offsetYPosition;
    [SerializeField] private int _betweenDistance;
    [SerializeField] private int _blockWidth;
    [SerializeField] private int _blockHeight;
    [SerializeField] private Vector2 _anchorMin;
    [SerializeField] private Vector2 _anchorMax;
    [SerializeField] private List<ScoreCounter> _scoreCounters;

    private RectTransform _canvasRectTransform;
    private float _canvasHeight;
    private List<TextMeshProUGUI> _uiTexts = new();

    private void OnDisable()
    {
        foreach (ScoreCounter scoreCounter in _scoreCounters)
        {
            UnsubscribeEvent(scoreCounter);
        }
    }

    private void Awake()
    {
        _canvasRectTransform = _canvasTransform.GetComponent<RectTransform>();
        _canvasHeight = _canvasRectTransform.sizeDelta.y;
        Initialize();
    }

    public void CreateUIText()
    {
        GameObject textObject = new GameObject($"UIText-{_uiTexts.Count}");
        textObject.transform.SetParent(_canvasTransform, false);
        TextMeshProUGUI uiTextComponent = textObject.AddComponent<TextMeshProUGUI>();
        _uiTexts.Add(uiTextComponent);
        SetDefaultProperties(uiTextComponent);
        SetUITextPosition(uiTextComponent);
    }

    public void AddScoreCounter(ScoreCounter scoreCounter)
    {
        _scoreCounters.Add(scoreCounter);
    }

    public void SubscribeEvent(ScoreCounter scoreCounter)
    {
        scoreCounter.Changed += AssignValue;
    }

    public void UnsubscribeEvent(ScoreCounter scoreCounter)
    {
        scoreCounter.Changed -= AssignValue;
    }

    private void Initialize()
    {
        if (_scoreCounters.Count > 0)
        {
            for (int i = 0; i < _scoreCounters.Count; i++)
            {
                CreateUIText();
                SubscribeEvent(_scoreCounters[i]);
            }
        }
    }

    private void SetDefaultProperties(TextMeshProUGUI uiText)
    {
        uiText.fontSize = _fontSize;
        uiText.color = _color;
        uiText.alignment = _textAlignment;
    }

    private void SetUITextPosition(TextMeshProUGUI uiText)
    {
        int divider = 2;
        int index = _uiTexts.IndexOf(uiText);
        RectTransform rectTransform = uiText.GetComponent<RectTransform>();
        rectTransform.anchorMin = _anchorMin;
        rectTransform.anchorMax = _anchorMax;
        float xPosition = _blockWidth / divider + _offsetXPosition;
        float yPosition = _canvasHeight - (_blockHeight / divider + _offsetYPosition + _blockHeight * index + _betweenDistance * index);
        rectTransform.position = new Vector3(xPosition, yPosition, 0);
        rectTransform.sizeDelta = new Vector2(_blockWidth, _blockHeight);
    }

    private void AssignValue(ScoreCounter scoreCounter)
    {
        int summand = 1;
        int index = _scoreCounters.IndexOf(scoreCounter);
        _uiTexts[index].text = $"Base {index + summand}   Score {scoreCounter.Score.ToString()}";
    }
}
