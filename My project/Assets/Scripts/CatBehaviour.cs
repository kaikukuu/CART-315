using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class CatBehaviour : MonoBehaviour
{
    [SerializeField] private TaskManager _taskManager;
    [SerializeField] private TMP_Text _interactionPrompt;

    private bool _playerInRange;

    private void Awake()
    {
        Collider interactionCollider = GetComponent<Collider>();
        interactionCollider.isTrigger = true;

        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    private void Start()
    {
        if (_interactionPrompt != null)
            _interactionPrompt.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_playerInRange || _taskManager == null)
            return;

        if (_taskManager.IsRoomComplete)
        {
            if (_interactionPrompt != null)
                _interactionPrompt.gameObject.SetActive(false);
            return;
        }

        SetInteractionPrompt("Press E to drop or approach and press E give the item to the cat.");

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        _taskManager.InteractWithCat();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other))
            return;

        _playerInRange = true;
        if (_taskManager != null)
            _taskManager.SetPlayerInCatRange(true);

        if (_taskManager == null || _taskManager.IsRoomComplete)
            return;

        SetInteractionPrompt("Press E to give the item to the cat.");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other))
            return;

        _playerInRange = false;
        if (_taskManager != null)
            _taskManager.SetPlayerInCatRange(false);

        if (_interactionPrompt != null)
            _interactionPrompt.gameObject.SetActive(false);
    }

    private static bool IsPlayer(Collider other)
    {
        CharacterController playerController = other.GetComponentInParent<CharacterController>();
        return playerController != null;
    }

    private void SetInteractionPrompt(string message)
    {
        if (_interactionPrompt == null)
            return;

        _interactionPrompt.text = message;
        _interactionPrompt.gameObject.SetActive(true);
    }
}
