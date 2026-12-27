using System.Collections;
using UnityEngine;

/*
    For Tutorial Memory World
    Funcionalities:
        3 Fragments to collect: Mother, Recorder, Study
        Recorder fragment is locked inside a cabinet, a key echo is requried to unlock the cabinet
        Upon Reconstruction, lift the fog at the study area
*/
public class TutorialVisualStateController : MonoBehaviour
{
    [SerializeField] private TutorialMemoryState memoryState;
    [Header("Cabinet")]
    public GameObject openCabinetWithRecorder;
    public GameObject recorderFragment;

    [Header("Fragments")]
    public GameObject motherFragment;
    public GameObject studyFragment;

    [Header("Echoes")]
    public GameObject lockEcho;

    [Header("Study")]
    public GameObject studyFog;
    public bool StudyRestored { get; private set; }
    private TutorialMemoryEffects.StudyPeel studyPeel;
    private Coroutine studyPeelRoutine;

    void Start()
    {
        ResetVisuals();
    }

    public void OpenCabinet()
    {
        // Show the open cabinet + recorder artwork
        openCabinetWithRecorder.SetActive(true);
        // Activate the recorder fragment
        recorderFragment.SetActive(true);

        // Hide the lock sprite
        lockEcho.SetActive(false);
    }

    public void RestoreStudy()
    {
        if (StudyRestored) return;
        StudyRestored = true;
        if (studyFog == null) return;

        // The Manual suspends this component's input handling, while the GameObject remains active.
        if (gameObject.activeInHierarchy)
            studyPeel = TutorialMemoryEffects.StudyPeel.Create(transform, studyFog.GetComponent<SpriteRenderer>());
        // Unlock the actual Study immediately. Only the collider-free haze waits for the player to see it.
        studyFog.SetActive(false);
        if (studyPeel != null) studyPeelRoutine = StartCoroutine(PlayStudyPeel());
    }

    public void ResetVisuals()
    {
        StopStudyPeel();
        StudyRestored = false;
        if (memoryState != null) memoryState.ResetProgress();


        // Recorder fragment only appears after cabinet opens
        recorderFragment.SetActive(false);

        // These fragments start visible
        motherFragment.SetActive(true);
        studyFragment.SetActive(true);

        // Cabinet starts closed
        openCabinetWithRecorder.SetActive(false);
        lockEcho.SetActive(true);

        // Study starts covered by fog
        studyFog.SetActive(true);
    }

    private IEnumerator PlayStudyPeel()
    {
        Camera camera = Camera.main;
        // A correct reconstruction usually happens with the Manual paused and open.
        while (Time.deltaTime <= 0f || !studyPeel.DoorwayVisible(camera)) yield return null;
        for (float time = 0f; time < TutorialMemoryEffects.StudyPeel.Duration;)
        {
            yield return null;
            if (Time.deltaTime <= 0f) continue;
            time += Time.deltaTime;
            studyPeel.Draw(time);
        }
        studyPeel.Remove();
        studyPeel = null;
        studyPeelRoutine = null;
    }

    private void StopStudyPeel()
    {
        if (studyPeelRoutine != null) StopCoroutine(studyPeelRoutine);
        studyPeelRoutine = null;
        studyPeel?.Remove();
        studyPeel = null;
    }

    private void OnDisable()
    {
        if (!gameObject.activeInHierarchy) StopStudyPeel();
    }

    private void OnDestroy() => StopStudyPeel();
}
