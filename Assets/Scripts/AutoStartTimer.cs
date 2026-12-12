using UnityEngine;

public class AutoStartTimer : MonoBehaviour
{
    public TimerManager timerManager;

    void Start()
    {
        if (timerManager != null)
        {
            timerManager.StartTimer();
        }
        else
        {
            Debug.LogError("Timer Manager is not assigned!");
        }
    }
}