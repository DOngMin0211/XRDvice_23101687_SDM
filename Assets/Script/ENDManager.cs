
using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("분석 UI")]
    public AnalysisUI analysisUI;

    [Header("CLEAR 텍스트 2개")]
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

    private bool isClear = false;
    private bool isOpening = false;

    private Vector3 leftClosedPosition;
    private Vector3 rightClosedPosition;

    private void Awake()
    {
        if (leftDoor != null)
            leftClosedPosition = leftDoor.localPosition;

        if (rightDoor != null)
            rightClosedPosition = rightDoor.localPosition;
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
        if (isClear || analysisUI == null)
            return;

        if (analysisUI.IsAnalysisComplete())
        {
            ClearGame();
        }
    }

    private void ClearGame()
    {
        if (isClear)
            return;

        isClear = true;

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

        foreach (Behaviour script in scriptsToDisable)
        {
            if (script != null)
                script.enabled = false;
        }

        if (objectToActivate != null)
            objectToActivate.SetActive(true);

        // CLEAR가 되면 문 다시 열기
        if (!isOpening && leftDoor != null && rightDoor != null)
            StartCoroutine(OpenDoorsCoroutine());

        Debug.Log("분석 완료! CLEAR! 문 열기 시작");
    }

    private IEnumerator OpenDoorsCoroutine()
    {
        isOpening = true;

        Vector3 leftStart = leftDoor.localPosition;
        Vector3 rightStart = rightDoor.localPosition;

        Vector3 leftTarget =
            leftClosedPosition + new Vector3(doorOpenDistance, 0f, 0f);

        Vector3 rightTarget =
            rightClosedPosition + new Vector3(-doorOpenDistance, 0f, 0f);

        float duration = 1f / Mathf.Max(doorMoveSpeed, 0.01f);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, Mathf.Clamp01(elapsed / duration));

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
