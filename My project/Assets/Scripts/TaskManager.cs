using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class WordPuzzlePrompt
{
    public string word;
    public string correctItemId;
}

public class TaskManager : MonoBehaviour
{
    [Header("Room challenge")]
    [SerializeField] private WordPuzzlePrompt[] _prompts;
    [SerializeField] private PuzzleItem[] _roomItems;
    [SerializeField] private Collider _exitBlocker;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private bool _startsActive;

    [Header("Room UI")]
    [SerializeField] private TMP_Text _wordText;
    [SerializeField] private TMP_Text _carriedItemText;
    [SerializeField] private TMP_Text _feedbackText;
    [SerializeField] private TMP_Text _retryCountText;

    private int _currentPromptIndex;
    private int _retryCount;
    private PuzzleItem _carriedItem;
    private bool _isRoomComplete;
    private bool _isReady;
    private bool _isActive;
    private bool _playerInCatRange;

    public bool IsRoomComplete => _isRoomComplete;
    public bool IsActive => _isActive;
    public int RetryCount => _retryCount;
    public bool CanPickUpItem =>
        _isReady && _isActive && !_isRoomComplete && _carriedItem == null;

    private void Update()
    {
        if (!_isReady || !_isActive || _isRoomComplete || _carriedItem == null ||
            _playerInCatRange || Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
        {
            return;
        }

        _carriedItem.ReturnToRoom();
        _carriedItem = null;
        RefreshRoomUI();
        SetFeedback("Item released. Pick up another item if you want.");
    }

    private void Start()
    {
        bool configurationIsValid = true;
        _isActive = _startsActive;

        if (_prompts != null && _prompts.Length > 0 && _roomItems != null)
        {
            for (int i = 0; i < _prompts.Length; i++)
            {
                if (_prompts[i] == null || string.IsNullOrWhiteSpace(_prompts[i].correctItemId))
                    continue;

                for (int j = 0; j < _roomItems.Length; j++)
                {
                    if (_roomItems[j] != null &&
                        !string.IsNullOrWhiteSpace(_roomItems[j].ItemId) &&
                        string.Equals(
                            _prompts[i].correctItemId.Trim(),
                            _roomItems[j].ItemId.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }
                }

            }
        }

        if (configurationIsValid)
            ShufflePrompts();

        _isReady = configurationIsValid;
        RefreshRoomUI();

        if (_isReady && _isActive)
            SetFeedback("Find and bring the item that matches the cat's word.");

        if (!_isReady)
            enabled = false;
    }

    // This method shuffles the prompts array to randomize the order of the word prompts for the room
    private void ShufflePrompts()
    {
        for (int i = _prompts.Length - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);
            WordPuzzlePrompt prompt = _prompts[i];
            _prompts[i] = _prompts[randomIndex];
            _prompts[randomIndex] = prompt;
        }
    }

    // This method is called to activate the room challenge, allowing the player to start interacting with the items and the cat
    public void ActivateRoom()
    {
        if (!_isReady || _isRoomComplete)
            return;

        _isActive = true;
        RefreshRoomUI();
        SetFeedback("Find the item that matches the cat's word.");
    }


    public bool TryPickUpItem(PuzzleItem item, Collider playerCollider)
    {
        if (!_isReady || !_isActive || _isRoomComplete || item == null || playerCollider == null) // Check if the room is ready, active, not complete, and the item and player collider are valid
            return false;

        if (_carriedItem != null)
        {
            SetFeedback("You are already carrying an item. Bring it to the cat first.");
            return false;
        }

        _carriedItem = item;
        item.SetCarried(playerCollider);
        RefreshRoomUI();
        SetFeedback("Press E to release an item. Approach and drop it for the cat.");
        return true;
    }
    // This method is called to set whether the player is in range of the cat, which affects whether they can interact with the cat to deliver an item
    public void SetPlayerInCatRange(bool isInRange)
    {
        _playerInCatRange = isInRange;
    }

    // This method is called when the player interacts with the cat, and it checks if the carried item matches the current prompt's correct item ID
    public void InteractWithCat()
    {
        if (!_isReady || !_isActive)
            return;

        if (_isRoomComplete)
            return;

        CompleteTask1();
    }

    public void CompleteTask1()
    {
        if (!_isReady || !_isActive || _isRoomComplete)
            return;

        if (_carriedItem == null)
        {
            SetFeedback("Pick up an item before bringing it to the cat.");
            return;
        }

        // Check if the carried item's ID matches the correct item ID for the current prompt
        WordPuzzlePrompt prompt = _prompts[_currentPromptIndex];
        if (!string.Equals(
                _carriedItem.ItemId.Trim(),
                prompt.correctItemId.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            _retryCount++;
            RestartRoomPuzzle();
            return;
        }

        _carriedItem.MarkDelivered(); // Mark the item as delivered and prevent it from being picked up again
        _carriedItem = null;
        _currentPromptIndex++;
        RefreshRoomUI();

        // If the player has completed all prompts, mark the room as complete; otherwise, provide feedback that the correct item was delivered
        if (_currentPromptIndex >= _prompts.Length)
        {
            CompleteRoom();
            return;
        }

        SetFeedback("Correct!");
    }

    private void CompleteRoom()
    {
        if (_isRoomComplete)
            return;

        _isRoomComplete = true;
        _exitBlocker.enabled = false;
        SetFeedback("You beat the game! Room 1 is complete.");

        if (_retryCountText != null)
        {
            _retryCountText.text = "Correct items: " + _currentPromptIndex + "/" + _prompts.Length +
                "\nRoom retries: " + _retryCount;
        }

        _gameManager.RegisterCompletedPuzzleRetries(_retryCount);
        _gameManager.RegisterRoomCompleted(this);
    }

    private void RestartRoomPuzzle()
    {
        _carriedItem = null;
        _currentPromptIndex = 0;
        ShufflePrompts();

        for (int i = 0; i < _roomItems.Length; i++)
            _roomItems[i].ResetForRoom();

        RefreshRoomUI();
        SetFeedback("Wrong item. Room restarting. Start again from the first word.");
    }

    private void RefreshRoomUI()
    {
        if (!_isActive)
            return;

        if (_wordText != null)
        {
            _wordText.text = _prompts != null &&
                _currentPromptIndex < _prompts.Length &&
                _prompts[_currentPromptIndex] != null
                ? "Cat says: " + _prompts[_currentPromptIndex].word
                : string.Empty;
        }

        if (_carriedItemText != null)
        {
            _carriedItemText.text = _carriedItem == null
                ? "Carrying: nothing"
                : "Carrying: " + _carriedItem.DisplayName;
        }

        if (_retryCountText != null)
        {
            int promptCount = _prompts == null ? 0 : _prompts.Length;
            _retryCountText.text = "Correct items: " + _currentPromptIndex + "/" + promptCount;
        }
    }

    private void SetFeedback(string message)
    {
        if (_feedbackText != null)
            _feedbackText.text = message;
    }
}
