using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("분석 UI")]
    public AnalysisUI analysisUI;

    [Header("발전기 및 온도 시스템")]
    public GeneratorRepair generator;
    public HeatCtrlSystem heatSystem;

    [Header("결과 텍스트 2개")]
    public TextMeshPro clearTMP1;
    public TextMeshPro clearTMP2;

    [Header("CLEAR 시 비활성화할 스크립트 5개")]
    public Behaviour[] scriptsToDisable = new Behaviour[5];

    [Header("CLEAR 시 활성화할 오브젝트")]
    public GameObject objectToActivate;

    [Header("CLEAR 시 다시 열 문")]
    public Transform leftDoor;
    public Transform rightDoor;

    [Header("문 이동 설정")]
    public float doorMoveSpeed = 4f;
    public float doorOpenDistance = 0.6f;

    [Header("게임 결과 사운드")]
    public AudioClip clearSound;
    public AudioClip gameOverSound;

    [Range(0f, 5f)]
    public float soundVolume = 5f;

    private AudioSource audioSource;

    private bool isClear = false;
    private bool isGameOver = false;
    private bool isOpening = false;

    private Vector3 leftClosedPosition;
    private Vector3 rightClosedPosition;

    private void Awake()
    {
        if (leftDoor != null)
            leftClosedPosition = leftDoor.localPosition;

        if (rightDoor != null)
            rightClosedPosition = rightDoor.localPosition;

        // AudioSource 가져오기 또는 자동 추가
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
    }

    private void Start()
    {
        if (clearTMP1 != null)
            clearTMP1.text = "";

        if (clearTMP2 != null)
            clearTMP2.text = "";
    }

    private void Update()
    {
        // 게임 결과가 이미 결정되었다면 실행하지 않음
        if (isClear || isGameOver)
            return;

        // 발전기와 온도 시스템이 모두 실패했는지 확인
        bool generatorFailed =
            generator != null && generator.IsGameOver();

        bool heatFailed =
            heatSystem != null && heatSystem.IsGameOver();

        // 두 시스템이 모두 실패한 경우에만 게임 오버
        if (generatorFailed && heatFailed)
        {
            GameOver();
            return;
        }

        // 디스크 분석 완료 확인
        if (analysisUI != null &&
            analysisUI.IsAnalysisComplete())
        {
            ClearGame();
        }
    }

    // =========================
    // 게임 클리어
    // =========================
    private void ClearGame()
    {
        if (isClear || isGameOver)
            return;

        isClear = true;

        // CLEAR 텍스트 출력
        if (clearTMP1 != null)
        {
            clearTMP1.text = "CLEAR!";
            clearTMP1.color = Color.green;
        }

        if (clearTMP2 != null)
        {
            clearTMP2.text = "CLEAR!";
            clearTMP2.color = Color.green;
        }

        // 기존 스크립트 비활성화
        foreach (Behaviour script in scriptsToDisable)
        {
            if (script != null)
                script.enabled = false;
        }

        // 지정한 오브젝트 활성화
        if (objectToActivate != null)
            objectToActivate.SetActive(true);

        // 클리어 사운드 재생
        if (clearSound != null)
        {
            audioSource.PlayOneShot(
                clearSound,
                soundVolume
            );

            Debug.Log("게임 클리어 사운드 재생");
        }

        // CLEAR가 되면 문 다시 열기
        if (!isOpening && leftDoor != null && rightDoor != null)
            StartCoroutine(OpenDoorsCoroutine());

        Debug.Log("분석 완료! CLEAR! 문 열기 시작");
    }

    // =========================
    // 게임 오버
    // =========================
    private void GameOver()
    {
        if (isClear || isGameOver)
            return;

        isGameOver = true;

        // OVER 텍스트 출력
        if (clearTMP1 != null)
        {
            clearTMP1.text = "OVER!";
            clearTMP1.color = Color.red;
        }

        if (clearTMP2 != null)
        {
            clearTMP2.text = "OVER!";
            clearTMP2.color = Color.red;
        }

        // 게임 오버 사운드 재생
        if (gameOverSound != null)
        {
            audioSource.PlayOneShot(
                gameOverSound,
                soundVolume
            );

            Debug.Log("게임 오버 사운드 재생");
        }

        Debug.Log("게임 오버! 발전기 전력 부족 또는 온도 과열");
    }

    // =========================
    // 클리어 후 문 열기
    // =========================
    private IEnumerator OpenDoorsCoroutine()
    {
        isOpening = true;

        Vector3 leftStart = leftDoor.localPosition;
        Vector3 rightStart = rightDoor.localPosition;

        Vector3 leftTarget =
            leftClosedPosition +
            new Vector3(doorOpenDistance, 0f, 0f);

        Vector3 rightTarget =
            rightClosedPosition +
            new Vector3(-doorOpenDistance, 0f, 0f);

        float duration =
            1f / Mathf.Max(doorMoveSpeed, 0.01f);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(elapsed / duration)
            );

            if (leftDoor != null)
                leftDoor.localPosition =
                    Vector3.Lerp(leftStart, leftTarget, t);

            if (rightDoor != null)
                rightDoor.localPosition =
                    Vector3.Lerp(rightStart, rightTarget, t);

            yield return null;
        }

        if (leftDoor != null)
            leftDoor.localPosition = leftTarget;

        if (rightDoor != null)
            rightDoor.localPosition = rightTarget;

        isOpening = false;

        Debug.Log("CLEAR 완료 후 양쪽 문이 열렸습니다.");
    }
}