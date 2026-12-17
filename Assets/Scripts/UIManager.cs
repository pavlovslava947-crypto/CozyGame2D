using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private JarsBuy _jarsBuy;
    [SerializeField] private TextMeshProUGUI _buyText;
    void Start()
    {
        _jarsBuy.TryBuyJars += OnTryBuyJars;
    }

    private void OnDisable()
    {
        _jarsBuy.TryBuyJars -= OnTryBuyJars;
    }

    private void OnTryBuyJars(bool success)
    {
        if (success) UpdateUI("");
        else UpdateUI("Вам нечего продавать");
    }

    private void UpdateUI(string text)
    {
        _buyText.text = text;
    }

   
}
