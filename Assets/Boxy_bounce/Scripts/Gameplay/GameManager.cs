using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OnefallGames;
using UnityEngine.SceneManagement;
using System.IO;
using UnityEngine.Serialization;
using System.Linq;

public enum GameState
{
    Prepare,
    Playing,
    Revive,
    GameOver,
}

public enum ItemType
{
    Bonus_Score,
    Coin,
    Magnet,
    Mystery_Box,
    Heart,
}

public enum MysteryBoxEventType
{ 
    Fixed_Item_Position,
    Fill_Coin,
    Maximum_Player_Speed,
    Collect_All_Coins,
    Fill_Obstacle,
    Destroy_All_Obstacles,
}

public enum StairPosition
{
    CENTER,
    MIDDLE_LEFT,
    MIDDLE_RIGHT,
    CORNER_LEFT,
    CORNER_RIGHT,
}

[System.Serializable]
public struct ItemData
{
    public ItemType itemType;
    public int scoreToCreate;
    [Range(0f, 1f)] public float frequency;
}

[System.Serializable]
public struct EventData
{
    public MysteryBoxEventType eventType;
    [Range(0f, 1f)] public float frequency;
}

[System.Serializable]
public struct MovingStairData
{
    public int minScoreToCreate;
    public int maxScoreToCreate;
    public float limitLeft;
    public float limitRight;
    public float minMovingSpeed;
    public float maxMovingSpeed;
    [Range(0f, 1f)] public float frequency;
    public LerpType[] lerpType;
}

public class GameManager : MonoBehaviour {

    public static GameManager Instance { private set; get; }
    public static event System.Action<GameState> GameStateChanged = delegate { };
    public static bool isRestart = false;

    public GameState GameState
    {
        get
        {
            return gameState;
        }
        private set
        {
            if (value != gameState)
            {
                gameState = value;
                GameStateChanged(gameState);
            }
        }
    }

    [Header("Gameplay Config")]
    [SerializeField] private float reviveWaitTime = 4f;
    [SerializeField] private int lifesAfterRevived = 1;
    [SerializeField] private int firstEmptyStairs = 5;
    [SerializeField] private int firstNormalStairs = 10;
    [SerializeField] private int minObstacleNumber = 1;
    [SerializeField] private int maxObstacleNumber = 3;
    [SerializeField] private int scoreToIncreaseObstacle = 150;
    [SerializeField] private float stairFadingTime = 1f;
    [SerializeField] private float stairScaleUpFactor = 3f;
    [SerializeField] private float textMeshMovingUpSpeed = 7f;
    [SerializeField] private float itemMovingSpeed = 7f;
    [SerializeField] private float waterColorLerpTime = 20f;
    [SerializeField] private Color[] waterColors;
    [SerializeField] private ItemData[] itemData;
    [SerializeField] private EventData[] mysteryBoxEventData;
    [SerializeField] private MovingStairData[] movingStairData;

    [Header("Gameplay References")]
    [SerializeField] private Material stairMaterial;
    [SerializeField] private Material waterMaterial;
    [SerializeField] private ParticleSystem coinExplodePrefab;
    [SerializeField] private ParticleSystem mysteryBoxExplodePrefab;
    [SerializeField] private ParticleSystem bonusScoreExplodePrefab;
    [SerializeField] private ParticleSystem heartExplodePrefab;
    [SerializeField] private ParticleSystem magnetExplodePrefab;
    [SerializeField] private ParticleSystem cubeExplodePrefab;

    [SerializeField] private Transform firstStair;
    [SerializeField] private GameObject stairPrefab;
    [SerializeField] private GameObject fadingStairPrefab;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject mysteryBoxPrefab;
    [SerializeField] private GameObject bonusScorePrefab;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private GameObject magnetPrefab;
    [SerializeField] private GameObject textMeshPrefab;
    [SerializeField] private GameObject[] obstaclePrefabs;

    public Vector3 StairSize { private set; get; }
    public float ReviveWaitTime { private set; get; }
    public float StairFadingTime { private set; get; }
    public int LifesAfterRevived { private set; get; }
    public bool IsRevived { private set; get; }


    private GameState gameState = GameState.GameOver;

    //List effects
    private List<ParticleSystem> listCoinExplode = new List<ParticleSystem>();
    private List<ParticleSystem> listMysteryBoxExplode = new List<ParticleSystem>();
    private List<ParticleSystem> listBonusScoreExplode = new List<ParticleSystem>();
    private List<ParticleSystem> listHeartExplode = new List<ParticleSystem>();
    private List<ParticleSystem> listMagnetExplode = new List<ParticleSystem>();
    private List<ParticleSystem> listCubeExplode = new List<ParticleSystem>();
    private List<FadingStairController> listFadingStairControl = new List<FadingStairController>();

    //List objects
    private List<StairController> listStairControl = new List<StairController>();
    private List<ItemController> listCoinControl = new List<ItemController>();
    private List<ItemController> listBonusScoreControl = new List<ItemController>();
    private List<ItemController> listMysteryBoxControl = new List<ItemController>();
    private List<ItemController> listHeartControl = new List<ItemController>();
    private List<ItemController> listMagnetControl = new List<ItemController>();
    private List<ObstacleController> listObstacleControl = new List<ObstacleController>(); 
    private List<TextMeshController> textMeshControl = new List<TextMeshController>();


    private Vector3 nextStairPos = Vector3.zero;
    private int obstacleNumber = 0;
    private bool isHandleMysteryBoxEvent = false;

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
        Application.targetFrameRate = 60;
        PrepareGame();
        AdsScript.instance.ShowBanner();
        //GoogleServices.Instance.LoadAchievementsData();
        //Debug.Log("Loading AchievementsData: " + GoogleServices.HopOverall);
        //Debug.Log("Loading AchievementsData: " + GoogleServices.StarsCollected);
    }

    public void PrepareGame()
    {

        //Fire event
        GameState = GameState.Prepare;
        gameState = GameState.Prepare;

        //Add another actions here

        //Assign variables
        ScoreManager.Instance.Reset();
        StairSize = firstStair.GetComponent<Renderer>().bounds.size;
        nextStairPos = firstStair.position + Vector3.forward * StairSize.z + Vector3.up * StairSize.y;
        ReviveWaitTime = reviveWaitTime;
        StairFadingTime = stairFadingTime;
        obstacleNumber = minObstacleNumber;
        LifesAfterRevived = lifesAfterRevived;
        IsRevived = false;

        //Assign stair
        CharacterInfo charInfo = CharacterManager.Instance.characters[CharacterManager.Instance.SelectedIndex].GetComponent<CharacterInfo>();
        stairPrefab.GetComponent<MeshFilter>().mesh = charInfo.stairMesh;
        stairPrefab.GetComponent<MeshRenderer>().material = charInfo.material;
        firstStair.GetComponent<MeshFilter>().mesh = charInfo.stairMesh;
        firstStair.GetComponent<MeshRenderer>().material = charInfo.material;


        //Create some stair without obstacles
        for (int i=0; i < firstEmptyStairs; i++)
        {
            StairController stairControl = GetStairControl();
            stairControl.gameObject.SetActive(true);
            stairControl.transform.position = nextStairPos;
            nextStairPos = stairControl.transform.position + Vector3.forward * StairSize.z + Vector3.up * StairSize.y;
            stairControl.CreateObjects(0, false, ItemType.Bonus_Score);
        }

        //Create some normal stairs (has obstacles)
        for(int i = 0; i < firstNormalStairs; i++)
        {
            CreateNextStair();
        }

        if (isRestart)
            PlayingGame();
    }


    /// <summary>
    /// Actual start the game
    /// </summary>
    public void PlayingGame()
    {
        //Fire event
        GameState = GameState.Playing;
        gameState = GameState.Playing;

        //Add another actions here
        StartBackgroundMusic(0.5f);
        StartCoroutine(IncreaseObstacleNumber());
        StartCoroutine(ChangingWaterColor());
    }


    /// <summary>
    /// Call Revive event
    /// </summary>
    public void Revive()
    {
        //Fire event
        GameState = GameState.Revive;
        gameState = GameState.Revive;

        //Add another actions here
        StopBackgroundMusic(0.5f);
    }


    /// <summary>
    /// Call GameOver event
    /// </summary>
    public void GameOver()
    {
        //Fire event
        GameState = GameState.GameOver;
        gameState = GameState.GameOver;

        //Add another actions here
        StopBackgroundMusic(0.5f);
        isRestart = true;
        Debug.Log("GameOver");
        AdsScript.instance.ShowInterstitialAd();
    }

    /// <summary>
    /// Load scene with given scene's name
    /// </summary>
    /// <param name="sceneName"></param>
    /// <param name="delay"></param>
    public void LoadScene(string sceneName, float delay)
    {
        StartCoroutine(LoadingScene(sceneName, delay));
    }

    private IEnumerator LoadingScene(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }

    private void StartBackgroundMusic(float delay)
    {
        StartCoroutine(PlayBackgroundMusic(delay));
    }

    private IEnumerator PlayBackgroundMusic(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (SoundManager.Instance.background != null)
            SoundManager.Instance.PlayMusic(SoundManager.Instance.background);
    }

    private void StopBackgroundMusic(float delay)
    {
        StartCoroutine(PauseBackgroundMusic(delay));
    }

    private IEnumerator PauseBackgroundMusic(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (SoundManager.Instance.background != null)
            SoundManager.Instance.StopMusic();
    }



    /// <summary>
    /// Get an inactive stair object
    /// </summary>
    /// <returns></returns>
    private StairController GetStairControl()
    {
        //Find in the list
        foreach(StairController o in listStairControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        StairController stairControl = Instantiate(stairPrefab, Vector3.zero, Quaternion.identity).GetComponent<StairController>();
        stairControl.gameObject.SetActive(false);
        listStairControl.Add(stairControl);
        return stairControl;
    }

    /// <summary>
    /// Get an inactive obstacle object
    /// </summary>
    /// <returns></returns>
    private ObstacleController GetObstacleControl()
    {
        //Find in the list
        foreach (ObstacleController o in listObstacleControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        int index = Random.Range(0, obstaclePrefabs.Length);
        ObstacleController obstacleControl = Instantiate(obstaclePrefabs[index], Vector3.zero, Quaternion.identity).GetComponent<ObstacleController>();
        obstacleControl.gameObject.SetActive(false);
        listObstacleControl.Add(obstacleControl);
        return obstacleControl;
    }


    /// <summary>
    /// Get an inactive coin object
    /// </summary>
    /// <returns></returns>
    private ItemController GetCoinControl()
    {
        //Find in the list
        foreach (ItemController o in listCoinControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ItemController coinControl = Instantiate(coinPrefab, Vector3.zero, Quaternion.identity).GetComponent<ItemController>();
        coinControl.gameObject.SetActive(false);
        listCoinControl.Add(coinControl);
        return coinControl;
    }

    /// <summary>
    /// Get an inactive bonus score object
    /// </summary>
    /// <returns></returns>
    private ItemController GetBonusScoreControl()
    {
        //Find in the list
        foreach (ItemController o in listBonusScoreControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ItemController bonusScore = Instantiate(bonusScorePrefab, Vector3.zero, Quaternion.identity).GetComponent<ItemController>();
        bonusScore.gameObject.SetActive(false);
        listBonusScoreControl.Add(bonusScore);
        return bonusScore;
    }


    /// <summary>
    /// Get an inactive heart object
    /// </summary>
    /// <returns></returns>
    private ItemController GetHeartControl()
    {
        //Find in the list
        foreach (ItemController o in listHeartControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ItemController heartControl = Instantiate(heartPrefab, Vector3.zero, Quaternion.identity).GetComponent<ItemController>();
        heartControl.gameObject.SetActive(false);
        listHeartControl.Add(heartControl);
        return heartControl;
    }

    /// <summary>
    /// Get an inactive magnet object
    /// </summary>
    /// <returns></returns>
    private ItemController GetMagnetControl()
    {
        //Find in the list
        foreach (ItemController o in listMagnetControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ItemController magnetControl = Instantiate(magnetPrefab, Vector3.zero, Quaternion.identity).GetComponent<ItemController>();
        magnetControl.gameObject.SetActive(false);
        listMagnetControl.Add(magnetControl);
        return magnetControl;
    }


    /// <summary>
    /// Get an inactive mystery box object
    /// </summary>
    /// <returns></returns>
    private ItemController GetMysteryBoxControl()
    {
        //Find in the list
        foreach (ItemController o in listMysteryBoxControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ItemController mysteryBoxControl = Instantiate(mysteryBoxPrefab, Vector3.zero, Quaternion.identity).GetComponent<ItemController>();
        mysteryBoxControl.gameObject.SetActive(false);
        listMysteryBoxControl.Add(mysteryBoxControl);
        return mysteryBoxControl;
    }


    /// <summary>
    /// Get an inactive text mesh object
    /// </summary>
    /// <returns></returns>
    private TextMeshController GetTextMeshControl()
    {
        //Find in the list
        foreach (TextMeshController o in textMeshControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        TextMeshController textMesh = Instantiate(textMeshPrefab, Vector3.zero, Quaternion.identity).GetComponent<TextMeshController>();
        textMesh.gameObject.SetActive(false);
        textMeshControl.Add(textMesh);
        return textMesh;
    }

    
    ///////////////////////////////////////////////////////Get effects


    /// <summary>
    /// Get an inactive fading stair object
    /// </summary>
    /// <returns></returns>
    private FadingStairController GetFadingStairControl()
    {
        //Find in the list
        foreach (FadingStairController o in listFadingStairControl)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        FadingStairController fadingStairControl = Instantiate(fadingStairPrefab, Vector3.zero, Quaternion.identity).GetComponent<FadingStairController>();
        fadingStairControl.gameObject.SetActive(false);
        listFadingStairControl.Add(fadingStairControl);
        return fadingStairControl;
    }

    /// <summary>
    /// Get an inactive coin explode particle
    /// </summary>
    /// <returns></returns>
    private ParticleSystem GetCoinExplode()
    {
        //Find in the list
        foreach(ParticleSystem o in listCoinExplode)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ParticleSystem coinExplode = Instantiate(coinExplodePrefab, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
        coinExplode.gameObject.SetActive(false);
        listCoinExplode.Add(coinExplode);
        return coinExplode;
    }

    /// <summary>
    /// Get an inactive mystery box explode particle
    /// </summary>
    /// <returns></returns>
    private ParticleSystem GetMysteryExplode()
    {
        //Find in the list
        foreach (ParticleSystem o in listMysteryBoxExplode)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ParticleSystem mysteryBoxExplode = Instantiate(mysteryBoxExplodePrefab, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
        mysteryBoxExplode.gameObject.SetActive(false);
        listMysteryBoxExplode.Add(mysteryBoxExplode);
        return mysteryBoxExplode;
    }

    /// <summary>
    /// Get an inactive bonus score explode particle
    /// </summary>
    /// <returns></returns>
    private ParticleSystem GetBonusScoreExplode()
    {
        //Find in the list
        foreach (ParticleSystem o in listBonusScoreExplode)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ParticleSystem bonusScoreExplode = Instantiate(bonusScoreExplodePrefab, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
        bonusScoreExplode.gameObject.SetActive(false);
        listBonusScoreExplode.Add(bonusScoreExplode);
        return bonusScoreExplode;
    }

    /// <summary>
    /// Get an inactive heart explode particle
    /// </summary>
    /// <returns></returns>
    private ParticleSystem GetHeartExplode()
    {
        //Find in the list
        foreach (ParticleSystem o in listHeartExplode)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ParticleSystem heartObjectExplode = Instantiate(heartExplodePrefab, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
        heartObjectExplode.gameObject.SetActive(false);
        listHeartExplode.Add(heartObjectExplode);
        return heartObjectExplode;
    }


    /// <summary>
    /// Get an inactive magnet explode particle
    /// </summary>
    /// <returns></returns>
    private ParticleSystem GetMagnetExplode()
    {
        //Find in the list
        foreach (ParticleSystem o in listMagnetExplode)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ParticleSystem magnetObjectExplode = Instantiate(magnetExplodePrefab, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
        magnetObjectExplode.gameObject.SetActive(false);
        listMagnetExplode.Add(magnetObjectExplode);
        return magnetObjectExplode;
    }


    /// <summary>
    /// Get an inactive cube explode particle
    /// </summary>
    /// <returns></returns>
    private ParticleSystem GetCubeExplode()
    {
        //Find in the list
        foreach (ParticleSystem o in listCubeExplode)
        {
            if (!o.gameObject.activeInHierarchy)
                return o;
        }

        //Didn't find one -> create new one
        ParticleSystem cubeExplode = Instantiate(cubeExplodePrefab, Vector3.zero, Quaternion.identity).GetComponent<ParticleSystem>();
        cubeExplode.gameObject.SetActive(false);
        listCubeExplode.Add(cubeExplode);
        return cubeExplode;
    }

    /// <summary>
    /// Increase obstacle number base on score
    /// </summary>
    /// <returns></returns>
    private IEnumerator IncreaseObstacleNumber()
    {
        while (gameState == GameState.Playing)
        {
            int divideTime = ScoreManager.Instance.Score / scoreToIncreaseObstacle;
            int originalObstacleNumber = minObstacleNumber;
            for(int i = 0; i < divideTime; i++)
            {
                originalObstacleNumber++;
                scoreToIncreaseObstacle += 50;
            }
            obstacleNumber = originalObstacleNumber;
            if (obstacleNumber >= maxObstacleNumber)
                obstacleNumber = maxObstacleNumber;
            yield return null;
        }
    }


    /// <summary>
    /// Changing color of water material form water color array
    /// </summary>
    /// <returns></returns>
    private IEnumerator ChangingWaterColor()
    {
        int previousIndex = 0;
        while (gameState == GameState.Playing)
        {
            int newIndex = Random.Range(0, waterColors.Length);
            while (newIndex == previousIndex)
            {
                newIndex = Random.Range(0, waterColors.Length);
            }

            previousIndex = newIndex;
            Color startColor = waterMaterial.color;
            Color endColor = waterColors[newIndex];
            float t = 0;
            while (t < waterColorLerpTime)
            {
                t += Time.deltaTime;
                float factor = t / waterColorLerpTime;
                waterMaterial.color = Color.Lerp(startColor, endColor, factor);
                yield return null;
            }
        }
    }


    /// <summary>
    /// Play given particle and disable it
    /// </summary>
    /// <param name="par"></param>
    /// <returns></returns>
    private IEnumerator PlayerParticle(ParticleSystem par)
    {
        par.Play();
        yield return new WaitForSeconds(par.main.startLifetimeMultiplier);
        par.gameObject.SetActive(false);
    }



    ///////////////////////////////////////////////////////////Coroutine handles Mystery Box events



    /// <summary>
    /// Disable all obstacles from the nearest to farest
    /// </summary>
    /// <returns></returns>
    private IEnumerator DestroyingAllObstacles()
    {
        isHandleMysteryBoxEvent = true;

        List<ObstacleController> listResult = new List<ObstacleController>();
        List<ObstacleController> activeObstacles = new List<ObstacleController>();
        foreach(ObstacleController o in listObstacleControl)
        {
            if (o.gameObject.activeInHierarchy)
                activeObstacles.Add(o);
        }

        while (activeObstacles.Count > 0)
        {
            int index = 0;
            float minDistance = activeObstacles[index].transform.position.z;
            for (int i = 1; i < activeObstacles.Count; i++)
            {
                Vector2 viewportPos = Camera.main.WorldToViewportPoint(activeObstacles[i].transform.position);
                if (viewportPos.y <= -0.1f)
                {
                    activeObstacles.Remove(activeObstacles[i]);
                    yield return null;
                }
                else if (activeObstacles[i].transform.position.z < minDistance)
                {
                    minDistance = activeObstacles[i].transform.position.z;
                    index = i;
                }
            }

            listResult.Add(activeObstacles[index]);
            activeObstacles.Remove(activeObstacles[index]);
            yield return null;
        }

        for (int i = 0; i < listResult.Count; i++)
        {
            listResult[i].Explode();
            yield return new WaitForSeconds(0.05f);
        }

        isHandleMysteryBoxEvent = false;
    }


    /// <summary>
    /// Disable all coins from the nearest to farest
    /// </summary>
    /// <returns></returns>
    private IEnumerator CollectingAllCoins()
    {
        isHandleMysteryBoxEvent = true;

        List<ItemController> listResult = new List<ItemController>();
        List<ItemController> activeCoins = new List<ItemController>();
        foreach(ItemController o in listCoinControl)
        {
            if (o.gameObject.activeInHierarchy)
                activeCoins.Add(o);
        }

        while (activeCoins.Count > 0)
        {
            int index = 0;
            float minDistance = activeCoins[index].transform.position.z;
            for (int i = 1; i < activeCoins.Count; i++)
            {
                Vector2 viewportPos = Camera.main.WorldToViewportPoint(activeCoins[i].transform.position);
                if (viewportPos.y <= -0.1f)
                {
                    activeCoins.Remove(activeCoins[i]);
                    yield return null;
                }
                else if (activeCoins[i].transform.position.z < minDistance)
                {
                    minDistance = activeCoins[i].transform.position.z;
                    index = i;
                }
            }

            listResult.Add(activeCoins[index]);
            activeCoins.Remove(activeCoins[index]);
            yield return null;
        }

        for (int i = 0; i < listResult.Count; i++)
        {
            listResult[i].ExplodeCoin();
            yield return new WaitForSeconds(0.05f);
        }

        isHandleMysteryBoxEvent = false;
    }


    /// <summary>
    /// Moving all bonus score object to a fixed position the stair from the nearest to player to the farest
    /// </summary>
    /// <returns></returns>
    private IEnumerator FixingPositionForItem(ItemType itemType)
    {
        isHandleMysteryBoxEvent = true;

        List<ItemController> listResult = new List<ItemController>();
        List<ItemController> activeItems = new List<ItemController>();
        if (itemType == ItemType.Bonus_Score)
        {
            foreach(ItemController o in listBonusScoreControl)
            {
                if (o.gameObject.activeInHierarchy)
                    activeItems.Add(o);
            }
        }
        else if (itemType == ItemType.Coin)
        {
            foreach (ItemController o in listCoinControl)
            {
                if (o.gameObject.activeInHierarchy)
                    activeItems.Add(o);
            }
        }
        else
        {
            foreach (ItemController o in listMysteryBoxControl)
            {
                if (o.gameObject.activeInHierarchy)
                    activeItems.Add(o);
            }
        }

        while (activeItems.Count > 0)
        {
            int index = 0;
            float minDistance = activeItems[index].transform.position.z;
            for (int i = 1; i < activeItems.Count; i++)
            {
                float z = activeItems[i].transform.position.z;
                if (z <= PlayerController.Instance.transform.position.z + StairSize.z)
                {
                    activeItems.Remove(activeItems[i]);
                    yield return null;
                }
                else if (activeItems[i].transform.position.z < minDistance)
                {
                    minDistance = activeItems[i].transform.position.z;
                    index = i;
                }
            }

            listResult.Add(activeItems[index]);
            activeItems.Remove(activeItems[index]);
            yield return null;
        }

        List<StairPosition> listPosName = new List<StairPosition>()
        { StairPosition.CENTER, StairPosition.MIDDLE_RIGHT, StairPosition.MIDDLE_LEFT, StairPosition.CORNER_LEFT, StairPosition.CORNER_RIGHT };
        int posNameIndex = Random.Range(0, listPosName.Count);
        for (int i = 0; i < listResult.Count; i++)
        {
            if (listResult[i].gameObject.activeInHierarchy)
            {
                listResult[i].MoveToPosition(itemMovingSpeed, listPosName[posNameIndex]);
                yield return new WaitForSeconds(0.03f);
            }        
        }

        isHandleMysteryBoxEvent = false;
    }


    /// <summary>
    /// Create a coin on the stair if there is no coin object was created on that stair before
    /// </summary>
    /// <returns></returns>
    private IEnumerator FillingCoins()
    {
        isHandleMysteryBoxEvent = true;

        List<StairController> listResult = new List<StairController>();
        List<StairController> activeStairs = new List<StairController>();
        foreach(StairController o in listStairControl)
        {
            if (o.gameObject.activeInHierarchy)
                activeStairs.Add(o);
        }

        while (activeStairs.Count > 0)
        {
            int index = 0;
            float minDistance = activeStairs[index].transform.position.z;
            for (int i = 1; i < activeStairs.Count; i++)
            {
                float z = activeStairs[i].transform.position.z;
                if (z <= PlayerController.Instance.transform.position.z + StairSize.z )
                {
                    activeStairs.Remove(activeStairs[i]);
                    yield return null;
                }
                else if (activeStairs[i].transform.position.z < minDistance)
                {
                    minDistance = activeStairs[i].transform.position.z;
                    index = i;
                }
            }

            listResult.Add(activeStairs[index]);
            activeStairs.Remove(activeStairs[index]);
            yield return null;
        }

        for(int i = 0; i < listResult.Count; i++)
        {
            listResult[i].FillCoins();
            yield return new WaitForSeconds(0.03f);
        }

        isHandleMysteryBoxEvent = false;
    }


    /// <summary>
    /// Create full obstacle on the stair
    /// </summary>
    /// <returns></returns>
    private IEnumerator FillingObstacles()
    {
        Debug.Log("Filling obstacle");
        isHandleMysteryBoxEvent = true;

        List<StairController> listResult = new List<StairController>();
        List<StairController> activeStairs = new List<StairController>();
        foreach (StairController o in listStairControl)
        {
            if (o.gameObject.activeInHierarchy)
                activeStairs.Add(o);
        }

        while (activeStairs.Count > 0)
        {
            int index = 0;
            float minDistance = activeStairs[index].transform.position.z;
            for (int i = 1; i < activeStairs.Count; i++)
            {
                float z = activeStairs[i].transform.position.z;
                if (z <= PlayerController.Instance.transform.position.z + StairSize.z * 2f)
                {
                    activeStairs.Remove(activeStairs[i]);
                    yield return null;
                }
                else if (activeStairs[i].transform.position.z < minDistance)
                {
                    minDistance = activeStairs[i].transform.position.z;
                    index = i;
                }
            }

            listResult.Add(activeStairs[index]);
            activeStairs.Remove(activeStairs[index]);
            yield return null;
        }

        for (int i = 0; i < listResult.Count; i++)
        {
            listResult[i].FillObstacles();
            yield return new WaitForSeconds(0.03f);
        }

        isHandleMysteryBoxEvent = false;
    }



    //////////////////////////////////////Publish functions

    /// <summary>
    /// Load the saved screenshot
    /// </summary>
    /// <returns></returns>
    public Texture LoadedScrenshot()
    {
        byte[] bytes = File.ReadAllBytes(ShareManager.Instance.ScreenshotPath);
        Texture2D tx = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, false);
        tx.LoadImage(bytes);
        return tx;
    }

    /// <summary>
    /// Continue the game
    /// </summary>
    public void SetContinueGame()
    {
        IsRevived = true;
        PlayingGame();
    }


    //////////////////////////////////////////////////////////Create objects functions


    /// <summary>
    /// Create next stair object
    /// </summary>
    public void CreateNextStair()
    {
        StairController stairControl = GetStairControl();
        stairControl.gameObject.SetActive(true);
        stairControl.transform.position = nextStairPos;
        nextStairPos = stairControl.transform.position + Vector3.forward * StairSize.z + Vector3.up * StairSize.y;


        List<ItemData> listData = new List<ItemData>();
        foreach(ItemData o in itemData)
        {
            if (ScoreManager.Instance.Score >= o.scoreToCreate)
                listData.Add(o);
        }

        ItemType itemToCreate = ItemType.Bonus_Score;
        for (int i = 0; i < listData.Count; i++)
        {
            if (Random.value <= listData[i].frequency)
            {
                itemToCreate = listData[i].itemType;
                break;
            }
        }
        stairControl.CreateObjects(Random.Range(0, obstacleNumber + 1), true, itemToCreate);

        int score = ScoreManager.Instance.Score;
        foreach(MovingStairData o in movingStairData)
        {
            if (score >= o.minScoreToCreate && score < o.maxScoreToCreate)
            {
                float movingSpeed = Random.Range(o.minMovingSpeed, o.maxMovingSpeed);
                LerpType lerpType = o.lerpType[Random.Range(0, o.lerpType.Length)];
                stairControl.Move(o.frequency, o.limitLeft, o.limitRight, movingSpeed, lerpType);
                break;
            }
        }
    }

    /// <summary>
    /// Create obstacle object at given position
    /// </summary>
    /// <param name="localPos"></param>
    public void CreateObstacle(Vector3 localPos, Transform parent)
    {
        ObstacleController obstacleControl = GetObstacleControl();
        obstacleControl.transform.SetParent(parent);
        obstacleControl.gameObject.SetActive(true);
        obstacleControl.transform.localPosition = localPos;
        obstacleControl.transform.eulerAngles = Vector3.up * 45f;
        //Debug.Log("Creating Obstacle");
    }

    /// <summary>
    /// Create coin object at given position
    /// </summary>
    /// <param name="localPos"></param>
    public void CreateCoin(Vector3 localPos, Transform parent)
    {
        ItemController coin = GetCoinControl();
        coin.transform.SetParent(parent);
        coin.gameObject.SetActive(true);
        coin.transform.localPosition = localPos;
    }


    /// <summary>
    /// Create bonus score object at given position
    /// </summary>
    /// <param name="localPos"></param>
    public void CreateBonusScore(Vector3 localPos, Transform parent)
    {
        ItemController bonusScoreControl = GetBonusScoreControl();
        bonusScoreControl.transform.SetParent(parent);
        bonusScoreControl.gameObject.SetActive(true);
        bonusScoreControl.transform.localPosition = localPos;
    }

    /// <summary>
    /// Create mystery box object at given position
    /// </summary>
    /// <param name="localPos"></param>
    public void CreateMysteryBox(Vector3 localPos, Transform parent)
    {
        ItemController mysteryBoxControl = GetMysteryBoxControl();
        mysteryBoxControl.transform.SetParent(parent);
        mysteryBoxControl.gameObject.SetActive(true);
        mysteryBoxControl.transform.localPosition = localPos;
    }

    /// <summary>
    /// Create heart object at given position
    /// </summary>
    /// <param name="localPos"></param>
    public void CreateHeart(Vector3 localPos, Transform parent)
    {
        ItemController heartControl = GetHeartControl();
        heartControl.transform.SetParent(parent);
        heartControl.gameObject.SetActive(true);
        heartControl.transform.localPosition = localPos;
    }

    /// <summary>
    /// Create magnet object at given position
    /// </summary>
    /// <param name="localPos"></param>
    public void CreateMagnet(Vector3 localPos, Transform parent)
    {
        ItemController magnetControl = GetMagnetControl();
        magnetControl.transform.SetParent(parent);
        magnetControl.gameObject.SetActive(true);
        magnetControl.transform.localPosition = localPos;
    }

    /// <summary>
    /// Create text mesh object at given position
    /// </summary>
    /// <param name="bonusScore"></param>
    public void CreateTextMesh(Vector3 worldPos, int bonusScore)
    {
        TextMeshController textMesh = GetTextMeshControl();
        textMesh.gameObject.SetActive(true);
        textMesh.transform.position = worldPos;
        textMesh.SetScoreAndMoveUp(bonusScore, textMeshMovingUpSpeed);
    }


    ///////////////////////////////////////////////////Create effects functions 


    /// <summary>
    /// Create next stair object
    /// </summary>
    public void CreateFadingStair(Vector3 worldPos)
    {
        FadingStairController stairControl = GetFadingStairControl();
        stairControl.gameObject.SetActive(true);
        stairControl.transform.position = worldPos;
        stairControl.FadingGround(stairScaleUpFactor);
    }


    /// <summary>
    /// Play coin explode particle effect at given position
    /// Use this particle when player hit a coin 
    /// </summary>
    /// <param name="worldPos"></param>
    public void CreateCoinExplodeEffect(Vector3 worldPos)
    {
        ParticleSystem coinExplode = GetCoinExplode();
        coinExplode.gameObject.SetActive(true);
        coinExplode.transform.position = worldPos;
        StartCoroutine(PlayerParticle(coinExplode));
    }

    /// <summary>
    /// Play mystery box explode particle effect at given position
    /// Use this particle when player hit a mystery box 
    /// </summary>
    /// <param name="worldPos"></param>
    public void CreateMysteryBoxExplodeEffect(Vector3 worldPos)
    {
        ParticleSystem mysteryBoxExplode = GetMysteryExplode();
        mysteryBoxExplode.gameObject.SetActive(true);
        mysteryBoxExplode.transform.position = worldPos;
        StartCoroutine(PlayerParticle(mysteryBoxExplode));
    }

    /// <summary>
    /// Play bonus score explode particle effect at given position
    /// Use this particle when player hit a bonus score object
    /// </summary>
    /// <param name="worldPos"></param>
    public void CreateBonusScoreExplodeEffect(Vector3 worldPos)
    {
        ParticleSystem bonusScoreExplode = GetBonusScoreExplode();
        bonusScoreExplode.gameObject.SetActive(true);
        bonusScoreExplode.transform.position = worldPos;
        bonusScoreExplode.transform.eulerAngles = new Vector3(270, 0, 0);
        StartCoroutine(PlayerParticle(bonusScoreExplode));
    }


    /// <summary>
    /// Play heart explode particle effect at given position
    /// </summary>
    /// <param name="worldPos"></param>
    public void CreateHeartExplodeEffect(Vector3 worldPos)
    {
        ParticleSystem heartExplode = GetHeartExplode();
        heartExplode.gameObject.SetActive(true);
        heartExplode.transform.position = worldPos;
        StartCoroutine(PlayerParticle(heartExplode));
    }


    /// <summary>
    /// Play magnet explode particle effect at given position
    /// </summary>
    /// <param name="worldPos"></param>
    public void CreateMagnetExplodeEffect(Vector3 worldPos)
    {
        ParticleSystem magnetExplode = GetMagnetExplode();
        magnetExplode.gameObject.SetActive(true);
        magnetExplode.transform.position = worldPos;
        StartCoroutine(PlayerParticle(magnetExplode));
    }


    /// <summary>
    /// Play cube explode particle effect at given position
    /// </summary>
    /// <param name="worldPos"></param>
    public void CreateCubeExplodeEffect(Vector3 worldPos)
    {
        ParticleSystem cubeExplode = GetCubeExplode();
        cubeExplode.gameObject.SetActive(true);
        cubeExplode.transform.position = worldPos;
        StartCoroutine(PlayerParticle(cubeExplode));
    }
    

    /// <summary>
    /// Handle events for mystery box
    /// </summary>
    public void HandleMysteryBoxEvents()
    {
        if (!isHandleMysteryBoxEvent)
        {
            for (int i = 0; i < mysteryBoxEventData.Length; i++)
            {
                if (Random.value <= mysteryBoxEventData[i].frequency)
                {
                    MysteryBoxEventType eventType = mysteryBoxEventData[i].eventType;
                    if (eventType == MysteryBoxEventType.Destroy_All_Obstacles)
                    {
                        StartCoroutine(DestroyingAllObstacles());
                    }
                    else if (eventType == MysteryBoxEventType.Collect_All_Coins)
                    {
                        StartCoroutine(CollectingAllCoins());
                    }
                    else if (eventType == MysteryBoxEventType.Fill_Coin)
                    {
                        StartCoroutine(FillingCoins());
                    }
                    else if (eventType == MysteryBoxEventType.Fill_Obstacle)
                    {
                        StartCoroutine(FillingObstacles());
                    }                   
                    else if (eventType == MysteryBoxEventType.Maximum_Player_Speed)
                    {
                        PlayerController.Instance.MinimumMovingPoints();
                    }
                    else if (eventType == MysteryBoxEventType.Fixed_Item_Position)
                    {
                        if (Random.value <= 0.5f)
                            StartCoroutine(FixingPositionForItem(ItemType.Coin));
                        else
                            StartCoroutine(FixingPositionForItem(ItemType.Bonus_Score));
                    }

                    return;
                }
            }

            if (Random.value <= 0.5f)
                StartCoroutine(FixingPositionForItem(ItemType.Coin));
            else
                StartCoroutine(FixingPositionForItem(ItemType.Bonus_Score));
        }    
    }

}


