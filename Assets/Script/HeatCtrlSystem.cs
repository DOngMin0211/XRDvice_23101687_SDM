
using UnityEngine;
using TMPro;

public class HeatCtrlSystem : MonoBehaviour
{
    [Header("열기 설정")]
    public float heat = 150f;
    public float minHeat = 70f;
    public float maxHeat = 300f;
    public float gameOverHeat = 270f;

    [Header("열기 증가 설정")]
    public float increaseAmount = 20f;
    public float increaseInterval = 2f;
    public float startDelay = 3f;

    [Header("냉각 설정")]
    public float coolingSpeed = 30f;

    [Header("3D 텍스트 설정")]
    public TextMeshPro heatTMP1;
    public TextMeshPro heatTMP2;
    public TextMeshPro overTMP;

    private float heatTimer = 0f;
    private float startTimer = 0f;

    private bool isHeatActive = false;
    private bool isCooling = false;
    private bool isGameOver = false;

    private void Start()
    {
        heat = Mathf.Clamp(heat, minHeat, maxHeat);

        if (overTMP != null)
            overTMP.text = "";

        UpdateHeatUI();
    }

    // 문 열기 등 게임 시작 이벤트에서 호출
    public void StartHeatSystem()
    {
        if (isHeatActive || isGameOver)
            return;

        startTimer = 0f;
        heatTimer = 0f;
        isHeatActive = true;

        Debug.Log("냉각기 온도 시스템 시작");
    }

    // XR 버튼을 누르는 동안 호출할 함수
    public void StartCooling()
    {
        if (isGameOver)
            return;

        isCooling = true;
        Debug.Log("냉각 시작");
    }

    // XR 버튼에서 손을 떼면 호출할 함수
    public void StopCooling()
    {
        isCooling = false;
        Debug.Log("냉각 중지");
    }

    private void Update()
    {
        if (!isHeatActive || isGameOver)
            return;

        // 시작 지연
        if (startTimer < startDelay)
        {
            startTimer += Time.deltaTime;

            if (startTimer < startDelay)
                return;
        }

        // 냉각 버튼을 누르고 있는 동안
        if (isCooling)
        {
            heat -= coolingSpeed * Time.deltaTime;
            heat = Mathf.Clamp(heat, minHeat, maxHeat);

            UpdateHeatUI();
            return;
        }

        // 냉각 중이 아닐 때 온도 증가
        heatTimer += Time.deltaTime;

        if (heatTimer >= increaseInterval)
        {
            heatTimer -= increaseInterval;

            heat += increaseAmount;
            heat = Mathf.Clamp(heat, minHeat, maxHeat);

            UpdateHeatUI();
        }

        if (heat >= gameOverHeat)
        {
            ShowOver();
        }
    }

    private void ShowOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isHeatActive = false;
        isCooling = false;

        if (overTMP != null)
        {
            overTMP.text = "OVER!";
            overTMP.color = Color.red;
        }

        Debug.Log("냉각기 과열! OVER!");
    }

    private void UpdateHeatUI()
    {
        string heatText = heat.ToString("F0");

        if (heatTMP1 != null)
            heatTMP1.text = heatText;

        if (heatTMP2 != null)
            heatTMP2.text = heatText;
    }
}
