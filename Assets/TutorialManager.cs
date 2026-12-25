using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TutorialManager : MonoBehaviour {

    public static TutorialManager instance;

    public GameObject TutorialUI;

    public string[] TutorialTextList;
    public Text TutorialTxt;

    public int TutorialListIndex;

    public static bool TutorialIsDone;

    public bool TapToContinueActivated;

    private void Awake()
    {
        instance = this;
    }

    void Start () {
        TutorialUI.SetActive(false);

         LoadTutorialData();
	}
	
	void Update () {

        if (Input.GetMouseButton(0))
        {
            if (TapToContinueActivated)
            {
                TutorialUI.SetActive(false);
                SaveTutorialData();
                TapToContinueActivated = false;
                TutorialIsDone = true;
                ActivatePlayer();

            }
        }
            
            
          


    }

    IEnumerator TutorialTextsPlay()
    {
        TutorialTxt.text = ChangeText();
        yield return new WaitForSeconds(3);
        TutorialListIndex = 1;
        TutorialTxt.text = ChangeText();
        yield return new WaitForSeconds(3);
        TutorialListIndex = 2;
        TutorialTxt.text = ChangeText();
        TapToContinueActivated = true;
    }

    private void ActivatePlayer()
    {
        StartCoroutine(PlayerController.Instance.MovingForward());
    }

    private string ChangeText()
    {
        return TutorialTextList[TutorialListIndex];
    }

    public void OpenTutorial()
    {
          if (!TutorialIsDone)
         {
            TutorialUI.SetActive(true);

        StartCoroutine(TutorialTextsPlay());

         }
    }

    private void SaveTutorialData()
    {
        PlayerPrefs.SetInt("tutorial", 1);
    }

    private void LoadTutorialData()
    {
        int tutorialNum = PlayerPrefs.GetInt("tutorial", 0);
        if(tutorialNum ==1)
        {
            TutorialIsDone = true;
        }
        else
        {
            TutorialIsDone = false;
        }
    }
}
