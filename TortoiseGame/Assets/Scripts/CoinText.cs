using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class CoinText : MonoBehaviour
{
    TextMeshProUGUI _text;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        UpdateText();
    }

    private void OnEnable()
    {
        CoinManager.OnAddPoints += UpdateText;
        PlayerHealth.OnLivesChanged += UpdateText;
    }

    private void OnDisable()
    {
        CoinManager.OnAddPoints -= UpdateText;
        PlayerHealth.OnLivesChanged -= UpdateText;
    }

    public void UpdateText()
    {
        if (this == null || _text == null || !gameObject.activeInHierarchy) return;
        _text.text = $"Coins : {CoinManager.Amount} | Lives : {PlayerHealth.StaticLives}";
    }
}