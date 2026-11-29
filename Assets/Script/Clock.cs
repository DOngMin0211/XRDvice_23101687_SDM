
using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public TextMeshPro timerText;

    private float time = 0f;

    void Update()
    {
        time += Time.deltaTime;

        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}
