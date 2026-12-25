using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OnefallGames;


public enum PlayerState
{
    Prepare,
    Living,
    Die,
}

public class PlayerController : MonoBehaviour {

    public static PlayerController Instance { private set; get; }
    public static event System.Action<PlayerState> PlayerStateChanged = delegate { };

    public PlayerState PlayerState
    {
        get
        {
            return playerState;
        }

        private set
        {
            if (value != playerState)
            {
                value = playerState;
                PlayerStateChanged(playerState);
            }
        }
    }


    private PlayerState playerState = PlayerState.Die;


    [Header("Player Config")]
    [SerializeField] private int maxMovingPoints = 32;
    [SerializeField] private int minMovingPoints = 18;
    [SerializeField] private int scoreToDecreaseMovingPoints = 200;
    [SerializeField] private int movingPointsDecreaseAmount = 2;
    [SerializeField] private float bouncingHeight = 6f;
    [SerializeField] private float swipeSpeed = 12f;
    [SerializeField] private float crazyModeTime = 5f;
    [SerializeField] private float flashingDelay = 0.05f;
    [SerializeField] private float magnetTime = 10f;
    [SerializeField] private Color flashingColor = Color.white;
    [SerializeField] private Color greyOutColor = Color.black;

    [Header("Player References")]
    [SerializeField] private Transform fakeShadow;
    [SerializeField] private Transform trail;

    public Vector3 CurrentStairPos { private set; get; }
    public bool IsOnMagnetMode { private set; get; }

    public GameObject render = null;
    private MeshRenderer meshRender = null;
    private Vector3 velocity = Vector3.zero;
    private Vector3 lastPosition = Vector3.zero;
    private int playerLifes = 3;
    private float firstX = 0;
    private int movingPoints = 0;
    private int bonusScoreCount = 1;
    private bool isOnCrazyMode = false;
    private bool isBonusScore = false;
    private bool isFlashing = false;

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
        if (obj == GameState.Playing)
        {
            PlayerLiving();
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



    void Start () {

        PlayerPrepare();
	}
	
	// Update is called once per frame
	void Update () {
        if (TutorialManager.TutorialIsDone)
        {
            if (playerState == PlayerState.Living)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    firstX = Camera.main.ScreenToViewportPoint(Input.mousePosition).x;
                }
                else if (Input.GetMouseButton(0))
                {
                    float currentX = Camera.main.ScreenToViewportPoint(Input.mousePosition).x;

                    float distance = Mathf.Abs(Mathf.Abs(currentX) - Mathf.Abs(firstX));

                    if (distance >= 0.005f)
                    {
                        if (currentX > firstX) //Swipe right
                        {
                            Vector3 targetPos = transform.position + Vector3.right * swipeSpeed * Time.deltaTime;
                            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, 0.025f);
                        }
                        else if (currentX < firstX) //Swipe left
                        {
                            Vector3 targetPos = transform.position + Vector3.left * swipeSpeed * Time.deltaTime;
                            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, 0.025f);
                        }
                    }
                    firstX = currentX;
                }

                fakeShadow.eulerAngles = new Vector3(90, 0, 0);
                trail.eulerAngles = Vector3.zero;
            }
        }
	}

    private void PlayerPrepare()
    {
        //Fire event
        PlayerState = PlayerState.Prepare;
        playerState = PlayerState.Prepare;

        //Add another actions here

        //Cache components
        //render = GetComponent<Renderer>();
        meshRender = GetComponent<MeshRenderer>();

        //Replace character
        CharacterInfo charInfo = CharacterManager.Instance.characters[CharacterManager.Instance.SelectedIndex].GetComponent<CharacterInfo>();
        GetComponent<MeshFilter>().mesh = charInfo.GetComponent<MeshFilter>().sharedMesh;
        meshRender.material = charInfo.GetComponent<MeshRenderer>().sharedMaterial;

        movingPoints = maxMovingPoints;
        playerLifes = 3;
        isOnCrazyMode = false;
    }

    private void PlayerLiving()
    {
        //Fire event
        PlayerState = PlayerState.Living;
        playerState = PlayerState.Living;

        //Add another actions here

        if (GameManager.Instance.IsRevived)
        {
            fakeShadow.gameObject.SetActive(true);
            trail.gameObject.SetActive(true);
            meshRender.enabled = true;
            transform.position = new Vector3(0, lastPosition.y, lastPosition.z);
            playerLifes = GameManager.Instance.LifesAfterRevived;
            UIManager.Instance.UpdateLifesUI(playerLifes);
            StartCoroutine(FlashingPlayer());
        }

        StartCoroutine(MovingForward());
        StartCoroutine(DecreaseMovingPoints());
        UIManager.Instance.UpdateLifesUI(playerLifes);
    }

    private void PlayerDie()
    {
        //Fire event
        PlayerState = PlayerState.Die;
        playerState = PlayerState.Die;

        //Add another actions here

        //if (!GameManager.Instance.IsRevived)
        //{
        //    if (AdManager.Instance.IsRewardedVideoAdReady())
        //    {
        //        GameManager.Instance.Revive();
        //    }
        //    else
        //    {
        //        GameManager.Instance.GameOver();
        //    }
        //}
        //else
        //{
            GameManager.Instance.GameOver();
        //GoogleServices.Instance.SaveAchievementData();
        //Debug.Log("Saving AchievementsData" + GoogleServices.HopOverall);
        //Debug.Log("Saving AchievementsData" + GoogleServices.StarsCollected);
        //}
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playerState == PlayerState.Living)
        {
            if (other.CompareTag("Finish"))
            {
                if (!isFlashing)
                {
                    SoundManager.Instance.PlaySound(SoundManager.Instance.obstacle);
                    playerLifes--;
                    UIManager.Instance.UpdateLifesUI(playerLifes);
                    other.GetComponent<ObstacleController>().Explode();

                    if (playerLifes == 0)
                    {
                        //ShareManager.Instance.CreateScreenshot();
                        fakeShadow.gameObject.SetActive(false);
                        trail.gameObject.SetActive(false);
                        meshRender.enabled = false;
                        PlayerDie();
                    }
                    else
                    {
                        ScoreManager.Instance.AddScore(-25);
                        StartCoroutine(FlashingPlayer());
                    }
                }
            }
            else if (other.CompareTag("BonusScore"))
            {
                isBonusScore = true;
                bonusScoreCount++;
                ScoreManager.Instance.AddScore(bonusScoreCount);
                GameManager.Instance.CreateTextMesh(transform.position, bonusScoreCount);
            }
        }
    }

    //Calculate position for moving player
    private Vector3 CalculateQuadraticBezierPoint(float t, Vector3 from, Vector3 middle, Vector3 to)
    {
        return Mathf.Pow((1 - t), 2) * transform.position + 2 * (1 - t) * t * middle + Mathf.Pow(t, 2) * to;
    }



    //Move player forward
    public IEnumerator MovingForward()
    {
        List<Vector3> listPositions = new List<Vector3>();
        while (playerState == PlayerState.Living && TutorialManager.TutorialIsDone)
        {
            StartCoroutine(ResetBonusScoreCount());

            //GoogleServices.Instance.HopStreak++;
            //GoogleServices.HopOverall++;
           

            //Calculate the list position
            listPositions.Clear();
            Vector3 startPoint = transform.position;
            Vector3 endPoint = startPoint +
                               Vector3.forward * GameManager.Instance.StairSize.z +
                               Vector3.up * GameManager.Instance.StairSize.y;
            Vector3 midPoint = Vector3.Lerp(startPoint, endPoint, 0.5f) + Vector3.up * bouncingHeight;
            listPositions.Add(transform.position);
            for (int i = 1; i <= movingPoints; i++)
            {
                float t = i / (float)movingPoints;
                listPositions.Add(CalculateQuadraticBezierPoint(t, startPoint, midPoint, endPoint));
            }

            //Moving player to each point
            float tAngle = 360f / (float)listPositions.Count;
            float startTime = Time.time;
            for (int i = 0; i < listPositions.Count; i++)
            {
                transform.position = new Vector3(transform.position.x, listPositions[i].y, listPositions[i].z);
                //transform.RotateAround(transform.position, Vector3.right, tAngle);
                yield return null;
            }

            //Assign current stair position 
            Ray ray = new Ray(transform.position, Vector3.down);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 2f))
            {
                CurrentStairPos = hit.transform.position;
                Vector3 pos = CurrentStairPos + Vector3.up * 0.01f;
                GameManager.Instance.CreateFadingStair(pos);
            }
            else
            {
                SoundManager.Instance.PlaySound(SoundManager.Instance.fall);
                //ShareManager.Instance.CreateScreenshot();
                UIManager.Instance.UpdateLifesUI(0);
                PlayerDie();
                StartCoroutine(FallingDown());
                yield break;
            }
            lastPosition = trail.position;
        }
    }

    private IEnumerator FallingDown()
    {
        float time = 3f;
        while (playerState == PlayerState.Die)
        {
            transform.position += Vector3.down * 5f * Time.deltaTime;
            yield return null;
            time -= Time.deltaTime;
            if (time <= 0)
                break;
        }
    }

    private IEnumerator ResetBonusScoreCount()
    {
        yield return null;
        if (!isBonusScore)
        {
            SoundManager.Instance.PlaySound(SoundManager.Instance.scored);

            //Reset bonus score count
            bonusScoreCount = 1;
            ScoreManager.Instance.AddScore(1);
        }
        isBonusScore = false;
    }


    ///Decrease moving points (increase moving speed of the ball)
    private IEnumerator DecreaseMovingPoints()
    {
        while (playerState == PlayerState.Living)
        {
            int divideTime = ScoreManager.Instance.Score / scoreToDecreaseMovingPoints;
            int originalMovingPoints = maxMovingPoints;
            for (int i = 0; i < divideTime; i++)
            {
                originalMovingPoints -= movingPointsDecreaseAmount;
            }
            movingPoints = originalMovingPoints;
            if (movingPoints <= minMovingPoints)
                movingPoints = minMovingPoints;
            yield return null;

            while (isOnCrazyMode)
            {
                yield return null;
            }
        }
    }


    //Flashing player (change material's color)
    private IEnumerator FlashingPlayer()
    {
        isFlashing = true;
        //isFlashing = false;
        //Color originalColor = render.material.color;
        float time = 1f;
        while (time > 0)
        {
            if (playerState == PlayerState.Die)
                break;
            time -= flashingDelay;
            //render.material.color = flashingColor;
            //foreach (Renderer render in renders) {
            //    render.gameObject.SetActive(false);
            //}
            render.SetActive(false);
            yield return new WaitForSeconds(flashingDelay);
            //render.material.color = greyOutColor;
            //foreach (Renderer render in renders)
            //{
            //    render.gameObject.SetActive(true);
            //}
            render.SetActive(true);
            yield return new WaitForSeconds(flashingDelay);
        }
        render.SetActive(true);
        //render.material.color = originalColor;
        //foreach (Renderer render in renders)
        //{
        //    render.gameObject.SetActive(true);
        //}
        isFlashing = false;
    }

    private IEnumerator WaitAndDisableCrazyMode(int currentMovingPoints)
    {
        float t = 0;
        while (t < crazyModeTime)
        {
            t += Time.deltaTime;
            yield return null;
            if (playerState == PlayerState.Die)
            {
                break;
            }
        }
        movingPoints = currentMovingPoints;
        isOnCrazyMode = false;
    }

    private IEnumerator WaitAndDisableMagnetMode()
    {
        IsOnMagnetMode = true;
        yield return new WaitForSeconds(magnetTime);
        IsOnMagnetMode = false;
    }






    /// <summary>
    /// Increase player's life and update lifes UI
    /// </summary>
    /// <param name="amount"></param>
    public void IncreasePlayerLifes(int amount)
    {
        playerLifes += amount;
        if (playerLifes >= 3)
            playerLifes = 3;
        UIManager.Instance.UpdateLifesUI(playerLifes);
    }



    /// <summary>
    /// Minimum moving points to maximum player's speed
    /// </summary>
    public void MinimumMovingPoints()
    {
        if (!isOnCrazyMode)
        {
            int currentMovingPoints = movingPoints;
            movingPoints = minMovingPoints;
            isOnCrazyMode = true;
            StartCoroutine(WaitAndDisableCrazyMode(currentMovingPoints));
        }
    }


    /// <summary>
    /// Enable magnet mode, wait for a while then disable magnet mode
    /// </summary>
    public void EnableMagnetMode()
    {
        if (!IsOnMagnetMode)
        {
            StartCoroutine(WaitAndDisableMagnetMode());
            UIManager.Instance.HandleMagnetTime(magnetTime);
        }
    }
}
