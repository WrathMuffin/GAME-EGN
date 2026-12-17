using UnityEngine;
using TMPro;

public class UIDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreDisplay;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        GameEvents.OnScoreChange += UpdateScoreDisplay;

        UpdateScoreDisplay(GameManager.Instance.nTotalScore);
    }


    private void UpdateScoreDisplay(int score)
    {
        scoreDisplay.text = score.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDestroy()
    {
        GameEvents.OnScoreChange -= UpdateScoreDisplay;
    }
}
