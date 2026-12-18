using UnityEngine;
using TMPro;

public class UIDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreDisplay, HPDisplay;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        GameEvents.OnScoreChange += UpdateScoreDisplay;
        GameEvents.OnHPChange += UpdateHPDisplay;
    }


    private void UpdateScoreDisplay(int score)
    {
        scoreDisplay.text = score.ToString();
    }

    private void UpdateHPDisplay(float HP)
    {
        HPDisplay.text = HP.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDestroy()
    {
        GameEvents.OnScoreChange -= UpdateScoreDisplay;
        GameEvents.OnHPChange -= UpdateHPDisplay;
    }
}
