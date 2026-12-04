using UnityEngine;
using TMPro;

public class PopupManager : MonoBehaviour
{
    [SerializeField] GameObject popupWin;
    [SerializeField] GameObject popupLose;
    [SerializeField] GameObject popupBlank;
    [SerializeField] TextMeshProUGUI textTotalScore;
    [SerializeField] TextMeshProUGUI textRoundScore;
    [SerializeField] TextMeshProUGUI textTargetScore;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowWinPopup()
    {
        updateText();
        popupWin.SetActive(true);
        popupBlank.SetActive(true);
    }
    
    public void ShowLosePopup()
    {
        updateText();
        popupLose.SetActive(true);
        popupBlank.SetActive(true);
    }

    public void HideAllPopups()
    {
        popupWin.SetActive(false);
        popupLose.SetActive(false);
        popupBlank.SetActive(false);
    }

    private void updateText()
    {
        //Add the following in when it is possible to retrieve the variables from the manager script

        /*
        textTotalScore.text = "Total Score: " + totalScore;
        textRoundScore.text = "Round Score: " + roundScore;
        textTargetScore.text = "Target Score: " + targetScore;
        */
    }
}
