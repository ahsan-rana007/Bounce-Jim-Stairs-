using System.Collections;
using UnityEngine;
using OnefallGames;

public class ItemController : MonoBehaviour {

    [Header("Item Config")]
    [SerializeField] private float minRotatingSpeed = 150f;
    [SerializeField] private float maxRotatingSpeed = 300f;

    [Header("Item References")]
    [SerializeField] private ItemType itemType = ItemType.Coin;

    public ItemType ItemType { private set; get; }

    private StairController stairControl = null;
    private Vector3 size = Vector3.zero;
    private float rotatingSpeed = 0;
    private void OnEnable()
    {
        rotatingSpeed = Random.Range(minRotatingSpeed, maxRotatingSpeed);
        if (itemType == ItemType.Coin)
            StartCoroutine(MovingToPlayer());
    }
    private void Start()
    {
        size = GetComponent<Renderer>().bounds.size;
        ItemType = itemType;
    }

    private void Update()
    {
        if (itemType != ItemType.Bonus_Score)
        {
            transform.eulerAngles += Vector3.up * rotatingSpeed * Time.deltaTime;
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 upPos = Vector3.up * (size.y / 2f);
            if (itemType == ItemType.Coin)
            {
                //GoogleServices.StarsCollected++;
                SoundManager.Instance.PlaySound(SoundManager.Instance.coin);
                ExplodeCoin();     
            }
            else if (itemType == ItemType.Bonus_Score)
            {
                SoundManager.Instance.PlaySound(SoundManager.Instance.bonusScore);
                GameManager.Instance.CreateBonusScoreExplodeEffect(transform.position + upPos);
                transform.SetParent(null);
                gameObject.SetActive(false);
            }
            else if (itemType == ItemType.Mystery_Box)
            {
                SoundManager.Instance.PlaySound(SoundManager.Instance.item);
                GameManager.Instance.CreateMysteryBoxExplodeEffect(transform.position + upPos);
                GameManager.Instance.HandleMysteryBoxEvents();
                transform.SetParent(null);
                gameObject.SetActive(false);
            }
            else if (itemType == ItemType.Heart)
            {
                SoundManager.Instance.PlaySound(SoundManager.Instance.item);
                GameManager.Instance.CreateHeartExplodeEffect(transform.position);
                PlayerController.Instance.IncreasePlayerLifes(1);
                transform.SetParent(null);
                gameObject.SetActive(false);
            }
            else if (itemType == ItemType.Magnet)
            {
                SoundManager.Instance.PlaySound(SoundManager.Instance.item);
                GameManager.Instance.CreateMagnetExplodeEffect(transform.position);
                PlayerController.Instance.EnableMagnetMode();
                transform.SetParent(null);
                gameObject.SetActive(false);
            }           
        }       
    }


    /// <summary>
    /// Explode this coin 
    /// </summary>
    public void ExplodeCoin()
    {
        CoinManager.Instance.AddCoins(1);
        GameManager.Instance.CreateCoinExplodeEffect(transform.position + Vector3.up * (size.y / 2f));
        transform.SetParent(null);
        gameObject.SetActive(false);
    }


    /// <summary>
    /// Move this object to a fixed local position
    /// posName is the name of position: CENTER, MIDDLE_LEFT, MIDDLE_RIGHT, CORNER_LEFT, CORNER_RIGHT
    /// </summary>
    public void MoveToPosition(float speed, StairPosition posName)
    {
        StartCoroutine(MovingToFixedLocalPosition(speed, posName));
    }
    private IEnumerator MovingToFixedLocalPosition(float speed, StairPosition posName)
    {
        if (transform.parent == null)
            yield break;
        stairControl = transform.parent.GetComponent<StairController>();

        Vector3 startPos = transform.localPosition;
        Vector3 endPos = Vector3.zero;
        if (posName.Equals(StairPosition.CENTER))
            endPos = stairControl.Center;
        else if (posName.Equals(StairPosition.MIDDLE_LEFT))
            endPos = stairControl.MiddleLeft;
        else if (posName.Equals(StairPosition.MIDDLE_RIGHT))
            endPos = stairControl.MiddleRight;
        else if (posName.Equals(StairPosition.CORNER_LEFT))
            endPos = stairControl.ConnerLeft;
        else
            endPos = stairControl.ConnerRight;

        //Remove the obstacle at endPos if has one
        stairControl.RemoveObstacleAtPos(endPos);


        float movingTime = Vector3.Distance(startPos, endPos) / speed;
        float t = 0;
        while (t < movingTime)
        {
            t += Time.deltaTime;
            float factor = t / movingTime;
            transform.localPosition = Vector3.Lerp(startPos, endPos, factor);
            yield return null;
            if (transform.parent == null)
                yield break;
        }

    }


    /// <summary>
    /// Wait for magnet mode and moving to player
    /// </summary>
    /// <returns></returns>
    private IEnumerator MovingToPlayer()
    {
        yield return null;
        while (true)
        {
            if (PlayerController.Instance.IsOnMagnetMode)
            {
                if (transform.position.z > PlayerController.Instance.transform.position.z)
                {
                    float distance = Vector3.Distance(transform.position, PlayerController.Instance.transform.position);
                    if (distance <= 7f)
                    {
                        break;
                    }
                }                
            }
            yield return null;
        }

        transform.SetParent(null);
        while (true)
        {
            Vector3 direction = (PlayerController.Instance.transform.position - transform.position).normalized;
            transform.position += direction * 10f * Time.deltaTime;
            yield return null;
        }
    }
}
