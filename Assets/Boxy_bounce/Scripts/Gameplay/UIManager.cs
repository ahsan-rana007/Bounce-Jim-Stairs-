using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using OnefallGames;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {

    public static UIManager Instance { private set; get; }

    //Gameplay UI
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private Text scoreTxt;
    [SerializeField] private Text lvlTxt;
    [SerializeField] private Text coinsTxt;
    [SerializeField] private Text coinsTxt2;
    [SerializeField] private GameObject heart_0;
    [SerializeField] private GameObject heart_1;
    [SerializeField] private GameObject heart_2;
    [SerializeField] private Image magnetTimeImg;
    [SerializeField] private Congrats congrats;

    //Revive UI
    [SerializeField] private GameObject reviveUI;
    [SerializeField] private Image reviveCoverImg;

    //GameOver UI
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private Text gameNameTxt;
    [SerializeField] private Text bestScoreTxt;
  //  [SerializeField] private RawImage shareImage;
    [SerializeField] private GameObject freeCoinsBtn;
    [SerializeField] private Button dailyRewardBtn;
    [SerializeField] private Text dailyRewardText;
    [SerializeField] private GameObject playBtn;
    [SerializeField] private GameObject restartBtn;
    [SerializeField] private GameObject shareBtn;
    [SerializeField] private GameObject soundOnBtn;
    [SerializeField] private GameObject soundOffBtn;
    [SerializeField] private GameObject musicOnBtn;
    [SerializeField] private GameObject musicOffBtn;


    //Reward UI
    [SerializeField] private RewardedCoinsController rewardedCoinsControl;


    //References
    [SerializeField] private AnimationClip servicesBtns_Show;
    [SerializeField] private AnimationClip servicesBtns_Hide;
    [SerializeField] private AnimationClip settingBtns_Hide;
    [SerializeField] private AnimationClip settingBtns_Show;
    [SerializeField] private Animator settingAnim;
    [SerializeField] private Animator servicesAnim;

    private bool settingsShown;
    
    private void OnEnable()
    {
        GameManager.GameStateChanged += GameManager_GameStateChanged;
    }


    private void OnDisable()
    {
        GameManager.GameStateChanged -= GameManager_GameStateChanged;
    }

    private void GameManager_GameStateChanged(GameState obj)
    {
        if (obj == GameState.GameOver)
        {
            StartCoroutine(ShowGameOverUI(0.5f));
        }
        else if (obj == GameState.Playing)
        {
            gameplayUI.SetActive(true);
            magnetTimeImg.gameObject.SetActive(false);
            gameOverUI.SetActive(false);
            reviveUI.SetActive(false);
        }
        else if (obj == GameState.Revive)
        {
            StartCoroutine(ShowReviveUI(0.5f));
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            DestroyImmediate(Instance.gameObject);
            Instance = this;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }




    // Use this for initialization
    void Start () {


        if (!GameManager.isRestart) //This is the first load
        {
            gameplayUI.SetActive(false);
            reviveUI.SetActive(false);
            rewardedCoinsControl.gameObject.SetActive(false);
            gameOverUI.SetActive(true);

            bestScoreTxt.gameObject.SetActive(false);
         //   shareImage.gameObject.SetActive(false);
            freeCoinsBtn.SetActive(false);
            dailyRewardBtn.gameObject.SetActive(false);
            restartBtn.SetActive(false);
            shareBtn.SetActive(false);
            playBtn.SetActive(true);
        }
       
        lvlTxt.text = "Level: " + (ScoreManager.Instance.Score / (50 + ScoreManager.Instance.Score / 50) + 1);
    }
	
	// Update is called once per frame
	void Update () {

        UpdateMusicButtons();
        UpdateMuteButtons();

        scoreTxt.text = ScoreManager.Instance.Score.ToString();
	 
	    string level = "Level: " + ScoreManager.Instance.lvl;
	    if (level != lvlTxt.text && ScoreManager.Instance.prevLvl < ScoreManager.Instance.lvl) {
	        lvlTxt.text = level;
	        congrats.OnLevel();
	    }

	    ScoreManager.Instance.prevLvl = ScoreManager.Instance.lvl;

	    bestScoreTxt.text = "BEST: " + ScoreManager.Instance.BestScore.ToString();
        coinsTxt.text = CoinManager.Instance.Coins.ToString();
        coinsTxt2.text = CoinManager.Instance.Coins.ToString();

        if(DailyRewardManager.Instance.CanRewardNow())
        {
            dailyRewardText.text = "Grab";
            dailyRewardBtn.interactable = true;
        }
        else
        {
            string hours = DailyRewardManager.Instance.TimeUntilNextReward.Hours.ToString();
            string minutes = DailyRewardManager.Instance.TimeUntilNextReward.Minutes.ToString();
            string seconds = DailyRewardManager.Instance.TimeUntilNextReward.Seconds.ToString();
            dailyRewardText.text = hours + ":" + minutes + ":" + seconds;
            dailyRewardBtn.interactable = false;
        }

	}


    ////////////////////////////Publish functions
    public void PlayButtonSound()
    {
        SoundManager.Instance.PlaySound(SoundManager.Instance.button);
    }


    public void PlayBtn()
    {
        GameManager.Instance.PlayingGame();
        TutorialManager.instance.OpenTutorial();
    }
    public void RestartBtn(float delay)
    {
        GameManager.Instance.LoadScene(SceneManager.GetActiveScene().name, delay);
    }

    public void ShareBtn()
    {
        ShareManager.Instance.ShareScreenshotWithText();
    }

    public void CharacterBtn()
    {
        GameManager.Instance.LoadScene("Character", 0.5f);
    }
    public void SettingBtn()
    {
        if (settingsShown) {
            servicesAnim.SetTrigger("Show");
            settingAnim.SetTrigger("Hide");
        } else {
            servicesAnim.SetTrigger("Hide");
            settingAnim.SetTrigger("Show");
        }

        settingsShown = !settingsShown;
    }
    public void ToggleSound()
    {
        SoundManager.Instance.ToggleMute();
    }

    public void ToggleMusic()
    {
        SoundManager.Instance.ToggleMusic();
    }
    public void RateAppBtn()
    {
        Application.OpenURL(ShareManager.Instance.AppUrl);
    }

    public void FacebookBtn()
    {
       // FacebookManager.Instance.FacebookShare();
    }

    public void BackBtn()
    {
        if (settingsShown) {
            servicesAnim.SetTrigger("Show");
            settingAnim.SetTrigger("Hide");
        } else {
            servicesAnim.SetTrigger("Hide");
            settingAnim.SetTrigger("Show");
        }

        settingsShown = !settingsShown;
    }


    public void DailyRewardBtn()
    {
        DailyRewardManager.Instance.ResetNextRewardTime();
        StartReward(0.5f, DailyRewardManager.Instance.GetRandomReward());
    }


    public void FreeCoinsBtn()
    {
        freeCoinsBtn.SetActive(false);
        //  AdManager.Instance.ShowRewardedVideoAd();
       // AdmobManager.Instance.ShowRewardedVideo();

        StartCoroutine(checkReward());
    }

    IEnumerator checkReward()
    {
        yield return new WaitForSeconds(0.3f);
      /*  if (AdmobManager.Instance.RewardVidPlayed())
        {
            int coins = UnityEngine.Random.Range(50, 70) / 5 * 5;
            StartReward(0.1f, coins);
        }*/
    }

    public void ReviveBtn()
    {
        reviveUI.SetActive(false);
        
     //   AdManager.Instance.ShowRewardedVideoAd();
        GameManager.Instance.SetContinueGame();
    }

    public void SkipBtn()
    {
        reviveUI.SetActive(false);
        GameManager.Instance.GameOver();
    }



    /////////////////////////////Private functions
    private void UpdateMuteButtons()
    {
        if (SoundManager.Instance.IsMuted())
        {
            soundOnBtn.gameObject.SetActive(false);
            soundOffBtn.gameObject.SetActive(true);
        }
        else
        {
            soundOnBtn.gameObject.SetActive(true);
            soundOffBtn.gameObject.SetActive(false);
        }
    }


    private void UpdateMusicButtons()
    {
        if (SoundManager.Instance.IsMusicOff())
        {
            musicOffBtn.gameObject.SetActive(true);
            musicOnBtn.gameObject.SetActive(false);
        }
        else
        {
            musicOffBtn.gameObject.SetActive(false);
            musicOnBtn.gameObject.SetActive(true);
        }
    }


    private IEnumerator ShowGameOverUI(float delay)
    {
        yield return new WaitForSeconds(delay);

        gameplayUI.SetActive(false);
        gameOverUI.SetActive(true);

        gameNameTxt.gameObject.SetActive(false);
        bestScoreTxt.gameObject.SetActive(true);

        playBtn.SetActive(false);
        restartBtn.SetActive(true);
        //  freeCoinsBtn.SetActive(AdManager.Instance.IsRewardedVideoAdReady());

        //if (AdmobManager.Instance.RewardVidAvailable())
        //{
        //    freeCoinsBtn.SetActive(true);
        //}
        //else
        //{
        //    freeCoinsBtn.SetActive(false);
        //}

        dailyRewardBtn.gameObject.SetActive(true);
        // shareBtn.SetActive(true);
        // shareImage.gameObject.SetActive(true);
        //shareImage.texture = GameManager.Instance.LoadedScrenshot();
    }

    private IEnumerator ShowReviveUI(float delay)
    {
        yield return new WaitForSeconds(delay);

        reviveUI.SetActive(true);
        StartCoroutine(ReviveCountDown());
    }

    private IEnumerator ReviveCountDown()
    {
        float t = 0;
        while (t < GameManager.Instance.ReviveWaitTime)
        {
            if (!reviveUI.activeInHierarchy)
                yield break;
            t += Time.deltaTime;
            float factor = t / GameManager.Instance.ReviveWaitTime;
            reviveCoverImg.fillAmount = Mathf.Lerp(1, 0, factor);
            yield return null;
        }
        reviveUI.SetActive(false);
        GameManager.Instance.GameOver();
    }




    /// <summary>
    /// Start rewards coins with delay time
    /// </summary>
    /// <param name="delay"></param>
    /// <param name="coins"></param>
    public void StartReward(float delay, int coins)
    {
        StartCoroutine(RewardingCoins(delay, coins));
    }

    IEnumerator RewardingCoins(float delay, int coins)
    {
        yield return new WaitForSeconds(delay);
        rewardedCoinsControl.gameObject.SetActive(true);
        rewardedCoinsControl.StartReward(coins);
    }


    /// <summary>
    /// Update lifes UI base on heart count
    /// </summary>
    /// <param name="lifeCount"></param>
    public void UpdateLifesUI(int lifeCount)
    {
        if (lifeCount == 0)
        {
            heart_0.transform.GetChild(0).gameObject.SetActive(false);
            heart_1.transform.GetChild(0).gameObject.SetActive(false);
            heart_2.transform.GetChild(0).gameObject.SetActive(false);
        }
        else if (lifeCount == 1)
        {
            heart_0.transform.GetChild(0).gameObject.SetActive(true);
            heart_1.transform.GetChild(0).gameObject.SetActive(false);
            heart_2.transform.GetChild(0).gameObject.SetActive(false);
        }
        else if (lifeCount == 2)
        {
            heart_0.transform.GetChild(0).gameObject.SetActive(true);
            heart_1.transform.GetChild(0).gameObject.SetActive(true);
            heart_2.transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            heart_0.transform.GetChild(0).gameObject.SetActive(true);
            heart_1.transform.GetChild(0).gameObject.SetActive(true);
            heart_2.transform.GetChild(0).gameObject.SetActive(true);
        }
    }


    /// <summary>
    /// Enable UI for magnet mode
    /// </summary>
    /// <param name="time"></param>
    public void HandleMagnetTime(float time)
    {
        StartCoroutine(CoutingDownMagnetTime(time));
    }
    private IEnumerator CoutingDownMagnetTime(float time)
    {
        magnetTimeImg.gameObject.SetActive(true);
        float t = 0;
        while (t < time)
        {
            if (PlayerController.Instance.PlayerState == PlayerState.Die)
                break;
            t += Time.deltaTime;
            float factor = t / time;
            magnetTimeImg.fillAmount = Mathf.Lerp(1, 0, factor);
            yield return null;
        }
        magnetTimeImg.gameObject.SetActive(false);
        magnetTimeImg.fillAmount = 1;
    }
}
