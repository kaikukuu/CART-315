using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Rooms")]
    [SerializeField] private TaskManager[] _roomManagers;

    [Header("Completion UI")]
    [SerializeField] private GameObject _gameCompletePanel;
    [SerializeField] private TMP_Text _gameCompleteText;
    [SerializeField] private TMP_Text _totalRetryCountText;
    [SerializeField] private Image _fadeOverlay;
    [SerializeField] private float _completionFadeDuration = 1.5f;

    private int _totalRetryCount;
    private bool _isCompletingGame;

    private void Start()
    {
        _gameCompletePanel.SetActive(false);
        if (_totalRetryCountText != null)
            _totalRetryCountText.gameObject.SetActive(false);

        if (_fadeOverlay != null)
        {
            Color overlayColor = _fadeOverlay.color;
            overlayColor.a = 0f;
            _fadeOverlay.color = overlayColor;
        }
    }
    // This method is called by a TaskManager when its room is completed, and it registers the number of retries for that room
    public void RegisterCompletedPuzzleRetries(int retryCount)
    {

        _totalRetryCount = retryCount;
    }
    // This method is called by a TaskManager when its room is completed, and it triggers the game completion sequence
    public void RegisterRoomCompleted(TaskManager room)
    {
        if (!enabled || _isCompletingGame)
            return;

        _isCompletingGame = true;
        _gameCompleteText.text =
            "You beat the game! Room 1's six-item word puzzle is complete.\nWrong-item attempts: " +
            _totalRetryCount;

        if (_totalRetryCountText != null)
        {
            _totalRetryCountText.text = "Total retries: " + _totalRetryCount;
            _totalRetryCountText.gameObject.SetActive(true);
        }

        _gameCompletePanel.SetActive(true);
        _gameCompletePanel.transform.SetAsLastSibling(); // Ensure the panel is on top of other UI elements

        StartCoroutine(FadeToWinScreen());
    }

    // This coroutine handles fading in the overlay and showing the win screen and is borrowed from Prototype 4's implementation
    private IEnumerator FadeToWinScreen()
    {
        if (_fadeOverlay != null)
        {
            _fadeOverlay.gameObject.SetActive(true);
            if (_fadeOverlay.transform.parent == _gameCompletePanel.transform.parent)
                _fadeOverlay.transform.SetAsFirstSibling();

            float duration = Mathf.Max(_completionFadeDuration, 0f);
            float elapsed = 0f;
            Color overlayColor = _fadeOverlay.color;
            overlayColor.a = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                overlayColor.a = Mathf.Clamp01(elapsed / duration);
                _fadeOverlay.color = overlayColor;
                yield return null;
            }

            overlayColor.a = 1f;
            _fadeOverlay.color = overlayColor;
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None; // Unlock the cursor so the player can interact with the UI
        Cursor.visible = true;

    }

    // This method is called when the GameManager is destroyed, such as when the game ends or the scene is unloaded
    private void OnDestroy()
    {
        if (_isCompletingGame)
            Time.timeScale = 1f;
    }
}
