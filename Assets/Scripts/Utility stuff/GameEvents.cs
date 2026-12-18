using System;
using UnityEngine;

public class GameEvents : MonoBehaviour
{
    // notificaitions stuff

    public static event Action<int> OnScoreChange;
    public static event Action<float> OnHPChange;

    public static void scoreChange(int score)
    {
        OnScoreChange?.Invoke(score);
    }

    public static void updateHP(float HP)
    {
        OnHPChange?.Invoke(HP);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
