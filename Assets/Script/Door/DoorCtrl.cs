
using System.Collections;
using UnityEngine;

public class DoorCtrl : MonoBehaviour
{
    [Header("이동할 오브젝트")]
    public Transform keyLockKeyboard;
    public Transform leftDoor;
    public Transform rightDoor;

    [Header("문 이동 설정")]
    public float moveSpeed = 4f;

    [Header("활성화 코드")]
    public GeneratorRepair generator;
    public HeatCtrlSystem HeatCtrlSystem;

    private bool isOpen = false;
    private bool isMoving = false;

    private Vector3 closedLeftPosition;
    private Vector3 closedRightPosition;

    private void Awake()
    {
        // 문이 처음 배치된 위치를 닫힌 위치로 저장
        if (leftDoor != null)
            closedLeftPosition = leftDoor.localPosition;

        if (rightDoor != null)
            closedRightPosition = rightDoor.localPosition;
    }

    // 문 열기 버튼에서 호출
    public void OpenDoor()
    {
        if (isOpen || isMoving)
            return;

        StartCoroutine(OpenDoorsCoroutine());

        if (generator != null)
            generator.StartGenerator();

        if (HeatCtrlSystem != null)
            HeatCtrlSystem.StartHeatSystem();
    }

    private IEnumerator OpenDoorsCoroutine()
    {
        isMoving = true;

        Vector3 startLeft = leftDoor != null
            ? leftDoor.localPosition : Vector3.zero;

        Vector3 startRight = rightDoor != null
            ? rightDoor.localPosition : Vector3.zero;

        Vector3 targetLeft =
            closedLeftPosition + new Vector3(0.6f, 0f, 0f);

        Vector3 targetRight =
            closedRightPosition + new Vector3(-0.6f, 0f, 0f);

        float elapsed = 0f;
        float duration = 1f / Mathf.Max(moveSpeed, 0.01f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, Mathf.Clamp01(elapsed / duration));

            if (leftDoor != null)
                leftDoor.localPosition =
                    Vector3.Lerp(startLeft, targetLeft, t);

            if (rightDoor != null)
                rightDoor.localPosition =
                    Vector3.Lerp(startRight, targetRight, t);

            yield return null;
        }

        if (leftDoor != null)
            leftDoor.localPosition = targetLeft;

        if (rightDoor != null)
            rightDoor.localPosition = targetRight;

        isOpen = true;
        isMoving = false;

        Debug.Log("양쪽 문이 열렸습니다.");
    }

    // 다른 스크립트에서 호출하면 문 닫기
    public void CloseDoor()
    {
        if (!isOpen || isMoving)
            return;

        StartCoroutine(CloseDoorsCoroutine());
    }

    private IEnumerator CloseDoorsCoroutine()
    {
        isMoving = true;

        Vector3 startLeft = leftDoor != null
            ? leftDoor.localPosition : Vector3.zero;

        Vector3 startRight = rightDoor != null
            ? rightDoor.localPosition : Vector3.zero;

        float elapsed = 0f;
        float duration = 1f / Mathf.Max(moveSpeed, 0.01f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, Mathf.Clamp01(elapsed / duration));

            if (leftDoor != null)
                leftDoor.localPosition =
                    Vector3.Lerp(startLeft, closedLeftPosition, t);

            if (rightDoor != null)
                rightDoor.localPosition =
                    Vector3.Lerp(startRight, closedRightPosition, t);

            yield return null;
        }

        if (leftDoor != null)
            leftDoor.localPosition = closedLeftPosition;

        if (rightDoor != null)
            rightDoor.localPosition = closedRightPosition;

        isOpen = false;
        isMoving = false;

        Debug.Log("양쪽 문이 닫혔습니다.");
    }
}
