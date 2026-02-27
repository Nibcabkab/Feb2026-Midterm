using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private PlayerManager player;
    
    [Header("Crosshair")]
    [SerializeField] private Sprite _defaultCrosshair;
    [SerializeField] private Sprite _activeCrosshair;
    [SerializeField] private Image _crosshairImage;

    [Header("UI Text Elements")]
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Canvas _gameOverCanvas;
    [SerializeField] private Canvas _gameEndCanvas;

    private void Start()
    {
        player.OnHealthUpdate.AddListener(UpdateHealth);
    }

    public void SetCrosshairDefault()
    {
        _crosshairImage.sprite = _defaultCrosshair;
    }

    public void SetCrosshairActive()
    {
        _crosshairImage.sprite = _activeCrosshair;
    }

    public void UpdateHealth(float currentHealth)
    {
        _healthText.SetText($"Health: {Mathf.RoundToInt(currentHealth).ToString()}");
        if (currentHealth <= 0)
        {
            _healthText.SetText("Health: 0");
        }
    }

    public void FadeToGameEnd()
    {
        _gameEndCanvas.GetComponent<Fade>().FadeMe();
    }

    public void FadeToGameOver()
    {
        _gameOverCanvas.GetComponent<Fade>().FadeMe();
    }
}
