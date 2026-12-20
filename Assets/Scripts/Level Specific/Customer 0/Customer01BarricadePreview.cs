using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class Customer01BarricadePreview : MonoBehaviour
{
    [SerializeField] private PlayerController jade;
    [SerializeField] private BoxCollider2D barricade;
    [SerializeField] private GameObject prompt;
    [SerializeField] private string nextScenePath;
    [SerializeField, Min(0.01f)] private float replayRange = 0.42f;
    [SerializeField, Min(0.01f)] private float holdDuration = 0.4f;

    private float heldFor;
    private bool replaying;
    private bool open;
    private bool loading;

    // Not sure how permanent this script is, but assume this is using echo slot number 2.
    private PlayerInputSystem playerInputSystem;
    private InputAction useEcho2Key;

    void Awake()
    {
        playerInputSystem = new PlayerInputSystem();
        useEcho2Key = playerInputSystem.MemoryWorld.UseEcho2;
    }
    void OnEnable() => useEcho2Key.Enable();
    void OnDisable() => useEcho2Key.Disable();

    private void Update()
    {
        if (replaying || open) return;

        bool nearby = jade != null && barricade != null
            && Vector2.Distance(jade.transform.position, barricade.ClosestPoint(jade.transform.position)) <= replayRange;
        if (prompt != null && prompt.activeSelf != nearby) prompt.SetActive(nearby);

        // Customer 1's Echo inventory and reconstruction are still design markers in the blockout.
        // Holding slot 2 here previews the replay so the scene flow can be playtested.
        bool holdingSlot = useEcho2Key.IsPressed();
        heldFor = nearby && holdingSlot ? heldFor + Time.deltaTime : 0f;
        if (heldFor >= holdDuration) StartCoroutine(PlayBarricadeLift());
    }

    private IEnumerator PlayBarricadeLift()
    {
        replaying = true;
        if (prompt != null) prompt.SetActive(false);

        Transform barrier = barricade.transform;
        Vector3 fullScale = barrier.localScale;
        const float liftDuration = 0.32f;
        for (float time = 0f; time < liftDuration; time += Time.deltaTime)
        {
            barrier.localScale = new Vector3(fullScale.x,
                fullScale.y * Mathf.SmoothStep(1f, 0.15f, time / liftDuration), fullScale.z);
            yield return null;
        }

        barrier.gameObject.SetActive(false);
        open = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!open || loading || jade == null || other.attachedRigidbody == null ||
            other.attachedRigidbody.gameObject != jade.gameObject) return;

        int nextSceneIndex = SceneUtility.GetBuildIndexByScenePath(nextScenePath);
        if (nextSceneIndex < 0)
        {
            Debug.LogError($"Customer 1 scene is missing from the build scene list: {nextScenePath}", this);
            return;
        }

        loading = true;
        SceneManager.LoadSceneAsync(nextSceneIndex, LoadSceneMode.Single);
    }
}
