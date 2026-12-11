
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
    public float minHeatHoldTime = 5f;

    [Header("3D 텍스트 설정")]
    public TextMeshPro heatTMP1;
    public TextMeshPro heatTMP2;
    public TextMeshPro overTMP;

    [Header("열기 시스템 시작 사운드")]
    public AudioClip heatStartSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private AudioSource audioSource;

    private float heatTimer = 0f;
    private float startTimer = 0f;
    private float minHeatTimer = 0f;

    private bool isHeatActive = false;
    private bool isCooling = false;
    private bool isMinHeatHolding = false;
    private bool isGameOver = false;

    private void Start()
    {
        heat = Mathf.Clamp(heat, minHeat, maxHeat);

        if (overTMP != null)
        {
            overTMP.text = "";
            overTMP.gameObject.SetActive(false);
        }

        // AudioSource 가져오기 또는 자동 추가
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;

        UpdateHeatUI();
    }

    // 열기 시스템 시작
    public void StartHeatSystem()
    {
        if (isHeatActive || isGameOver)
            return;

        startTimer = 0f;
        heatTimer = 0f;
        minHeatTimer = 0f;
        isHeatActive = true;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        if (heatStartSound != null)
        {
            audioSource.PlayOneShot(heatStartSound, soundVolume);
            Debug.Log("열기 시스템 시작 사운드 재생");
        }
        else
        {
            Debug.LogWarning(
                "HeatCtrlSystem의 시작 사운드가 지정되지 않았습니다."
            );
        }

        Debug.Log("냉각기 온도 시스템 시작");
    }

    // XR 버튼을 누르는 동안 호출
    public void StartCooling()
    {
        if (isGameOver || isMinHeatHolding)
            return;

        isCooling = true;
        Debug.Log("냉각 시작");
    }

    // XR 버튼에서 손을 떼면 호출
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

        // 최저 온도 도달 후 일정 시간 유지
        if (isMinHeatHolding)
        {
            minHeatTimer += Time.deltaTime;

            if (minHeatTimer >= minHeatHoldTime)
            {
                isMinHeatHolding = false;
                isCooling = false;
                heatTimer = 0f;

                Debug.Log("최저 온도 유지 완료. 온도 증가 재개");
            }

            return;
        }

        // 냉각 버튼을 누르는 동안 온도 감소
        if (isCooling)
        {
            heat -= coolingSpeed * Time.deltaTime;
            heat = Mathf.Clamp(heat, minHeat, maxHeat);

            if (heat <= minHeat)
            {
                heat = minHeat;
                isCooling = false;
                isMinHeatHolding = true;
                minHeatTimer = 0f;

                Debug.Log("최저 온도 도달! 5초 유지 시작");
            }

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
        isMinHeatHolding = false;

        // heatTMP1만 숨기고 heatTMP2는 유지
        if (heatTMP1 != null)
            heatTMP1.gameObject.SetActive(false);

        // OVER! 표시
        if (overTMP != null)
        {
            overTMP.gameObject.SetActive(true);
            overTMP.text = "OVER!";
            overTMP.color = Color.red;
        }

        Debug.Log("냉각기 과열! OVER!");
    }

    // 게임 오버 여부 반환
    public bool IsGameOver()
    {
        return isGameOver;
    }

    private void UpdateHeatUI()
    {
        if (isGameOver)
            return;

        string heatText = heat.ToString("F0");

        if (heatTMP1 != null)
            heatTMP1.text = heatText;

        if (heatTMP2 != null)
            heatTMP2.text = heatText;
    }
}
