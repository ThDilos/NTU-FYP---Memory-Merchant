using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public enum Customer01ShopStage
{
    ReadyToOpen,
    AwaitingConversation,
    RingReady
}

public sealed class Customer01ShopIntro : MonoBehaviour
{
    [SerializeField] private ShopUIController shop;
    [SerializeField] private ProgressDIalogueManager returnDialogue;
    [SerializeField] private DialogueRunner dialogue;
    [SerializeField] private RectTransform interactionCanvas;
    [SerializeField] private RectTransform machineDropZone;

    private const string RingRequestNode = "Customer01_RingRequest";
    private const float CanvasUnitsPerPixel = 10f;
    private const int WalkFramesPerSecond = 8;
    private const int FramesPerStep = 4;
    // Coordinates are in the shop's world-space interaction canvas.
    private static readonly Vector2 CustomerStop = new Vector2(-290f, -200f);
    private static readonly Vector2 CustomerEntrance = new Vector2(-1810f, -200f);
    private static readonly Vector2 RingOnCounter = new Vector2(-125f, -88f);
    private Button openShop;
    private Button customer;
    private Sprite customerIdle;
    private Sprite[] customerWalk;
    private Image ring;
    private bool arriving;
    private bool talking;
    private bool enteringMemory;

    private static bool Eligible => TutorialRewardBridge.TutorialCompleted &&
        !TutorialRewardBridge.IsArchiveReplay && !TutorialRewardBridge.NeedsFirstEchoUpgrade;

    private bool CanInteract => Eligible && !shop.IsShopInputBlocked && !arriving && !talking &&
        (returnDialogue == null || !returnDialogue.HasPendingReturnDialogue) &&
        !dialogue.IsDialogueRunning && dialogue.DialogueTask.IsCompleted();

    private void Awake()
    {
        customerIdle = Resources.Load<Sprite>("Customer01/Customer");
        Sprite ringSprite = Resources.Load<Sprite>("Customer01/Ring");
        if (shop == null || dialogue == null || interactionCanvas == null || machineDropZone == null ||
            customerIdle == null || ringSprite == null)
        {
            Debug.LogError("Customer 1 shop intro needs the shop, dialogue, interaction canvas, and sprites.", this);
            enabled = false;
            return;
        }

        Image sign = MakeImage("Open Shop", new Vector2(330f, 108f), new Vector2(0f, -176f));
        sign.color = new Color(.25f, .16f, .10f);
        openShop = AddButton(sign, BeginArrival);
        var caption = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        caption.layer = sign.gameObject.layer;
        caption.transform.SetParent(sign.transform, false);
        var label = caption.GetComponent<TextMeshProUGUI>();
        label.text = "Open Shop";
        label.fontSize = 52f;
        label.color = new Color(1f, .91f, .74f);
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;

        customerWalk = Resources.LoadAll<Sprite>("Customer01/Walk");
        Array.Sort(customerWalk, (a, b) => string.CompareOrdinal(a.name, b.name));
        Image portrait = MakeImage("Customer 1", customerIdle.rect.size * CanvasUnitsPerPixel, CustomerStop);
        portrait.sprite = customerIdle;
        customer = AddButton(portrait, TalkToCustomer);

        ring = MakeImage("Customer 1 Ring", ringSprite.rect.size * CanvasUnitsPerPixel, RingOnCounter);
        ring.sprite = ringSprite;
        ring.gameObject.AddComponent<ShopManualDrag>().ConfigureRing(
            interactionCanvas, machineDropZone, CanDragRing, PlaceRingInMachine);
        openShop.gameObject.SetActive(false);
        customer.gameObject.SetActive(false);
        ring.gameObject.SetActive(false);
    }

    private Image MakeImage(string objectName, Vector2 size, Vector2 position)
    {
        var node = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        node.layer = interactionCanvas.gameObject.layer;
        var image = node.GetComponent<Image>();
        RectTransform rect = image.rectTransform;
        rect.SetParent(interactionCanvas, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return image;
    }

    private static Button AddButton(Image image, UnityEngine.Events.UnityAction clicked)
    {
        var button = image.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = image;
        button.onClick.AddListener(clicked);
        return button;
    }

    private void LateUpdate()
    {
        Customer01ShopStage stage = TutorialRewardBridge.CustomerShopStage;
        bool canInteract = CanInteract;
        openShop.gameObject.SetActive(canInteract && stage == Customer01ShopStage.ReadyToOpen);
        customer.gameObject.SetActive(Eligible && (arriving || stage != Customer01ShopStage.ReadyToOpen));
        customer.interactable = canInteract && stage == Customer01ShopStage.AwaitingConversation;
        customer.image.raycastTarget = customer.interactable;
        ring.gameObject.SetActive(Eligible && stage == Customer01ShopStage.RingReady && !enteringMemory);
        ring.raycastTarget = CanDragRing();

        string objective = null;
        if (canInteract)
        {
            switch (stage)
            {
                case Customer01ShopStage.ReadyToOpen: objective = "Open the shop when you're ready."; break;
                case Customer01ShopStage.AwaitingConversation: objective = "Speak to the customer at the counter."; break;
                case Customer01ShopStage.RingReady: objective = "Drag the ring into the Memory Machine."; break;
            }
        }
        shop.SetCustomerObjective(objective);
    }

    private void BeginArrival()
    {
        if (!CanInteract || TutorialRewardBridge.CustomerShopStage != Customer01ShopStage.ReadyToOpen) return;
        StartCoroutine(PlayArrival());
    }

    private IEnumerator PlayArrival()
    {
        arriving = true;
        shop.CustomerCutsceneActive = true;
        Image actor = customer.image;
        actor.rectTransform.anchoredPosition = CustomerEntrance;
        AudioManager.Instance?.PlaySFX("collect"); // Placeholder door chime.
        yield return new WaitForSecondsRealtime(.35f);

        const float duration = 4f;
        int lastStep = 0;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            Vector2 position = Vector2.Lerp(CustomerEntrance, CustomerStop, elapsed / duration);
            position.x = Mathf.Round(position.x / CanvasUnitsPerPixel) * CanvasUnitsPerPixel;
            actor.rectTransform.anchoredPosition = position;
            int animationFrame = Mathf.FloorToInt(elapsed * WalkFramesPerSecond);
            if (customerWalk.Length > 0)
                SetCustomerPose(customerWalk[animationFrame % customerWalk.Length]);
            int step = animationFrame / FramesPerStep;
            if (step != lastStep)
            {
                AudioManager.Instance?.PlayFootstep();
                lastStep = step;
            }
            yield return null;
        }
        SetCustomerPose(customerIdle);
        actor.rectTransform.anchoredPosition = CustomerStop;
        TutorialRewardBridge.AdvanceCustomerShop(Customer01ShopStage.AwaitingConversation);
        arriving = false;
        shop.CustomerCutsceneActive = false;
    }

    private void SetCustomerPose(Sprite pose)
    {
        Image actor = customer.image;
        if (actor.sprite == pose) return;
        actor.sprite = pose;
        actor.rectTransform.sizeDelta = pose.rect.size * CanvasUnitsPerPixel;
    }

    private async void TalkToCustomer()
    {
        if (!CanInteract || TutorialRewardBridge.CustomerShopStage != Customer01ShopStage.AwaitingConversation) return;
        if (dialogue.YarnProject == null || Array.IndexOf(dialogue.YarnProject.NodeNames, RingRequestNode) < 0)
        {
            Debug.LogError("Missing Customer 1 shop dialogue: " + RingRequestNode, this);
            return;
        }

        talking = true;
        shop.CustomerCutsceneActive = true;
        try
        {
            await dialogue.StartDialogue(RingRequestNode);
            await dialogue.DialogueTask;
            if (this != null && isActiveAndEnabled)
                TutorialRewardBridge.AdvanceCustomerShop(Customer01ShopStage.RingReady);
        }
        catch (Exception error) { Debug.LogException(error, this); }
        finally
        {
            talking = false;
            if (shop != null) shop.CustomerCutsceneActive = false;
        }
    }

    private bool CanDragRing() => CanInteract && TutorialRewardBridge.CustomerShopStage == Customer01ShopStage.RingReady;

    private bool PlaceRingInMachine()
    {
        if (!CanDragRing() || !shop.TryEnterCustomer01MemoryWorld()) return false;
        enteringMemory = true;
        ring.gameObject.SetActive(false);
        return true;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (arriving)
        {
            SetCustomerPose(customerIdle);
            customer.image.rectTransform.anchoredPosition = CustomerStop;
        }
        arriving = false;
        if (shop != null)
        {
            shop.CustomerCutsceneActive = false;
            shop.SetCustomerObjective(null);
        }
    }
}
