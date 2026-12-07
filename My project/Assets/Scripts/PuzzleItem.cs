using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class PuzzleItem : MonoBehaviour
{
    [SerializeField] private string _itemId;
    [SerializeField] private string _displayName;
    [SerializeField] private TaskManager _taskManager;

    private Collider _itemCollider;
    private Collider _carrierCollider; // The collider of the player currently carrying this item, if any
    private bool _isCarried;

    public string ItemId => _itemId; // The unique identifier for this item, used to match it with the correct prompt in the TaskManager
    public string DisplayName => string.IsNullOrWhiteSpace(_displayName) ? _itemId : _displayName; // The name to display for this item
    public TaskManager RoomTaskManager => _taskManager; // The TaskManager that manages the room this item belongs to

    private void Awake()
    {
        // Ensure the item has a trigger collider and a kinematic rigidbody for proper interaction
        _itemCollider = GetComponent<Collider>();
        _itemCollider.isTrigger = true;

        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    // The following methods handle the interaction of the item with the player and the TaskManager
    private void OnTriggerEnter(Collider other)
    {
        TryPickUpFromPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryPickUpFromPlayer(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!_isCarried && other == _carrierCollider)
            _carrierCollider = null;
    }

    // This method checks if the player can pick up the item and interacts with the TaskManager to handle the pickup
    private void TryPickUpFromPlayer(Collider other)
    {
        if (other.GetComponentInParent<CharacterController>() == null)
            return;

        if (other == _carrierCollider)
        {
            if (_itemCollider.bounds.Intersects(other.bounds))
                return;

            _carrierCollider = null;
        }

        if (_taskManager == null || !_taskManager.CanPickUpItem)
            return;

        _taskManager.TryPickUpItem(this, other);
    }

    // The following methods manage the state of the item when it is carried, returned, or delivered
    public void SetCarried(Collider playerCollider)
    {
        _isCarried = true;
        _carrierCollider = playerCollider;
        gameObject.SetActive(false);
    }

    public void ReturnToRoom()
    {
        _isCarried = false;
        gameObject.SetActive(true);

        if (_carrierCollider == null || !_itemCollider.bounds.Intersects(_carrierCollider.bounds))
            _carrierCollider = null;
    }

    public void MarkDelivered()
    {
        _isCarried = false;
        gameObject.SetActive(false);
    }

    public void ResetForRoom()
    {
        _isCarried = false;
        _carrierCollider = null;
        gameObject.SetActive(true);
    }
}
