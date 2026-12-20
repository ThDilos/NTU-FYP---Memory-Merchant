using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Pointer events come from the scene's existing InputSystemUIInputModule.
[DefaultExecutionOrder(100)]
public class ShopManualDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private ShopUIController shopUI;
    [SerializeField] private RectTransform dragSurface;
    [SerializeField] private RectTransform machineDropZone;
    [SerializeField] private Image dropHighlight;

    private RectTransform rect;
    private Vector2 originalPosition;
    private readonly UIPointerDragPosition dragPosition = new UIPointerDragPosition();
    private bool dragging;
    private int pointerId;
    private Func<bool> canDragRing;
    private Func<bool> enterCustomerMemory;

    private bool CanDrag => canDragRing != null
        ? canDragRing()
        : shopUI != null && shopUI.CanEnterTutorialMemoryWorld;


    private PlayerInputSystem playerInputSystem;
    private InputAction escapeKey;

    private void Awake() {
        rect = (RectTransform)transform;

        playerInputSystem = new PlayerInputSystem();
        escapeKey = playerInputSystem.UI.Cancel;
    }

    internal void ConfigureRing(RectTransform surface, RectTransform dropZone,
        Func<bool> canDrag, Func<bool> enterMemory)
    {
        dragSurface = surface;
        machineDropZone = dropZone;
        canDragRing = canDrag;
        enterCustomerMemory = enterMemory;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        // Recover from a release outside the Game view that never delivered EndDrag.
        if (dragging && eventData.pointerId == pointerId) CancelDrag();
        if (dragging || !CanDrag || dragSurface == null || machineDropZone == null)
            return;
        if (!dragPosition.Begin(rect, eventData)) return;
        originalPosition = rect.anchoredPosition;
        pointerId = eventData.pointerId;
        dragging = true;
        AudioManager.Instance?.PlayInteraction();
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging || eventData.pointerId != pointerId) return;
        if (!CanDrag) { CancelDrag(); return; }
        dragPosition.Move(eventData);
        Highlight(IsOverMachine(eventData));
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging || eventData.pointerId != pointerId) return;
        bool validDrop = IsOverMachine(eventData) && CanDrag;
        CancelDrag();
        if (validDrop && (enterCustomerMemory?.Invoke() ?? shopUI.TryEnterMemoryWorld()))
            AudioManager.Instance?.PlayCollection();
    }

    private bool IsOverMachine(PointerEventData eventData) =>
        machineDropZone != null && RectTransformUtility.RectangleContainsScreenPoint(
            machineDropZone, eventData.position, eventData.pressEventCamera);

    private void Highlight(bool active)
    {
        if (dropHighlight != null)
            dropHighlight.color = active ? new Color(1f, 0.75f, 0.3f, 0.22f) : Color.clear;
    }

    private void CancelDrag()
    {
        if (dragging && rect != null) rect.anchoredPosition = originalPosition;
        dragging = false;
        dragPosition.Clear();
        Highlight(false);
    }

    private void Update()
    {
        if (dragging && (!CanDrag ||
            escapeKey.WasPerformedThisFrame()))
            CancelDrag();
    }

    private void LateUpdate() { if (dragging) dragPosition.Refresh(); }

    private void OnEnable() => escapeKey.Enable();
    private void OnDisable() {
        CancelDrag();
        escapeKey.Disable();
    }
    private void OnApplicationFocus(bool focused) { if (!focused) CancelDrag(); }
}
