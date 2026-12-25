using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class StairController : MonoBehaviour {

    [SerializeField] private Transform center;
    [SerializeField] private Transform middleLeft;
    [SerializeField] private Transform middleRight;
    [SerializeField] private Transform connerLeft;
    [SerializeField] private Transform connerRight;


    public Vector3 Center { private set; get; }
    public Vector3 MiddleLeft { private set; get; }
    public Vector3 MiddleRight { private set; get; }
    public Vector3 ConnerLeft { private set; get; }
    public Vector3 ConnerRight { private set; get; }



    private List<Transform> listTransform = new List<Transform>();
    private bool isCreatingObjects = false;
    private void Start()
    {
        Center = center.localPosition;
        MiddleLeft = middleLeft.localPosition;
        MiddleRight = middleRight.localPosition;
        ConnerLeft = connerLeft.localPosition;
        ConnerRight = connerRight.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
        {
            StartCoroutine(DisableObject());
        }
    }
    private IEnumerator DisableObject()
    {
        List<MeshRenderer> listChild = GetComponentsInChildren<MeshRenderer>().ToList();
        //Disable all child objects
        for (int i = 0; i < listChild.Count; i++)
        {
            //if (listChild[i].gameObject.tag!="obstacle") {
                listChild[i].transform.SetParent(null);
                listChild[i].gameObject.SetActive(false);
            //}
        }

        //Create next stair
        GameManager.Instance.CreateNextStair();

        yield return null;
        //Disable this object
        gameObject.SetActive(false);
    }


    /// <summary>
    /// Create obstacles, double score point and coins.
    /// If itemToCrease is Bonus_Score then nothing will be created.
    /// </summary>
    /// <param name="obstacleNumber"></param>
    public void CreateObjects(int obstacleNumber, bool createDoubleScoreObject, ItemType itemToCreate)
    {
        StartCoroutine(CreatingObjects(obstacleNumber, createDoubleScoreObject, itemToCreate));
    }
    private IEnumerator CreatingObjects(int obstacleNumber, bool createDoubleScoreObject, ItemType itemToCreate)
    {
        isCreatingObjects = true;

        //Add position for list
        listTransform.Clear();
        listTransform.Add(center);
        listTransform.Add(middleLeft);
        listTransform.Add(middleRight);
        listTransform.Add(connerLeft);
        listTransform.Add(connerRight);


        //Create obstacles
        for (int i = 0; i < obstacleNumber; i++)
        {
            int index = Random.Range(0, listTransform.Count);
            GameManager.Instance.CreateObstacle(listTransform[index].localPosition, transform);
            listTransform.Remove(listTransform[index]);
            yield return null;
        }

        //Create bonus score object       
        if (createDoubleScoreObject)
        {
            int index = Random.Range(0, listTransform.Count);
            GameManager.Instance.CreateBonusScore(listTransform[index].localPosition, transform);
            yield return null;
        }

        int itemIndex = Random.Range(0, listTransform.Count);
        if (itemToCreate == ItemType.Coin)
        {
            GameManager.Instance.CreateCoin(listTransform[itemIndex].localPosition, transform);
            listTransform.Remove(listTransform[itemIndex]);
        }
        else if (itemToCreate == ItemType.Heart)
        {
            Vector3 pos = listTransform[itemIndex].localPosition + Vector3.up * 0.2f;
            GameManager.Instance.CreateHeart(pos, transform);
            listTransform.Remove(listTransform[itemIndex]);
        }
        else if (itemToCreate == ItemType.Magnet)
        {
            Vector3 pos = listTransform[itemIndex].localPosition + Vector3.up * 0.2f;
            GameManager.Instance.CreateMagnet(pos, transform);
            listTransform.Remove(listTransform[itemIndex]);
        }
        else if (itemToCreate == ItemType.Mystery_Box)
        {
            Vector3 pos = listTransform[itemIndex].localPosition + Vector3.up * 0.2f;
            GameManager.Instance.CreateMysteryBox(pos, transform);
            listTransform.Remove(listTransform[itemIndex]);
        }
        yield return null;
        isCreatingObjects = false;
    }

    /// <summary>
    /// Remove obstacle at local position (if has one)
    /// </summary>
    /// <param name="localPos"></param>
    public void RemoveObstacleAtPos(Vector3 localPos)
    {
        ObstacleController[] obstacles = GetComponentsInChildren<ObstacleController>();
        foreach(ObstacleController o in obstacles)
        {
            if (o.transform.localPosition.Equals(localPos))
            {
                o.Explode();
                return;
            }
        }
    }


    /// <summary>
    /// Create a coin if there is no coin on the stair
    /// </summary>
    public void FillCoins()
    {
        if (!isCreatingObjects)
        {
            //If there is a coin object on the stair -> return
            ItemController[] itemControls = GetComponentsInChildren<ItemController>();
            foreach (ItemController o in itemControls)
            {
                if (o.ItemType == ItemType.Coin)
                    return;
            }

            //Create a coin
            if (listTransform.Count > 0)
            {
                StartCoroutine(FillingCoins());
            }
        }      
    }
    private IEnumerator FillingCoins()
    {
        //Create a coin at a random position on the stair
        int index = Random.Range(0, listTransform.Count);
        Vector3 worldPos = listTransform[index].TransformPoint(listTransform[index].localPosition);
        GameManager.Instance.CreateCoinExplodeEffect(worldPos);
        yield return null;
        GameManager.Instance.CreateCoin(listTransform[index].localPosition, transform);
        listTransform.Remove(listTransform[index]);
        yield return null;
    }




    /// <summary>
    /// Fill full obstacle on the stair
    /// </summary>
    public void FillObstacles()
    {
        if (!isCreatingObjects)
        {
            //Fill full obstacles
            StartCoroutine(FillingObstacles());
        }
    }
    private IEnumerator FillingObstacles()
    {
        //Find the position of bonus score object
        Vector3 bonusScorePos = Vector3.zero;
        ItemController[] itemControls = GetComponentsInChildren<ItemController>();
        foreach(ItemController o in itemControls)
        {
            if (o.ItemType == ItemType.Bonus_Score)
            {
                bonusScorePos = o.transform.localPosition;
                break;
            }
        }

        //Remove position that matched with bonus score's position
        for(int i = 0; i < listTransform.Count; i++)
        {
            if (listTransform[i].localPosition.Equals(bonusScorePos))
            {
                listTransform.Remove(listTransform[i]);
                yield return null;
                break;
            }
        }

        int count = listTransform.Count - 1;
        
        //Fill obstacles
        while (count > 0)
        { 
            count--;
            int index = Random.Range(0, listTransform.Count);
            GameManager.Instance.CreateCubeExplodeEffect(listTransform[index].TransformPoint(listTransform[index].localPosition));
            yield return null;
            GameManager.Instance.CreateObstacle(listTransform[index].localPosition, transform);
            listTransform.Remove(listTransform[index]);
            yield return null;
        }
    }


    /// <summary>
    /// Moving this stair. 
    /// frequency: the frequency decide this stair will move or not.
    /// limitLeft and limitRight: the limitation of left side and right side when the stair moving.
    /// speed: the speed to move the stair. 
    /// lerpType: the type for moving stair.
    /// </summary>
    /// <param name="frequency"></param>
    /// <param name="limitLeft"></param>
    /// <param name="limitRight"></param>
    /// <param name="speed"></param>
    /// <param name="lerpType"></param>
    public void Move(float frequency, float limitLeft, float limitRight, float speed, LerpType lerpType)
    {
        StartCoroutine(Moving(frequency, limitLeft, limitRight, speed, lerpType));
    }
    private IEnumerator Moving(float frequency, float limitLeft, float limitRight, float speed, LerpType lerpType)
    {
        if (Random.value <= frequency)
        {
            //Wait till the stair finished creating objects 
            while (isCreatingObjects)
            {
                yield return null;
            }

            float startX = transform.position.x;
            float endX = 0;
            if (Random.value <= 0.5f) //Move to limitLeft
            {
                endX = limitLeft;
                float movingTime = (startX - endX) / speed;
                float t = 0;
                while (t < movingTime)
                {
                    t += Time.deltaTime;
                    float factor = EasyType.MatchedLerpType(lerpType, t / movingTime);
                    Vector3 pos = transform.position;
                    pos.x = Mathf.Lerp(startX, endX, factor);
                    transform.position = pos;
                    yield return null;
                }

                while (true) //Move from limitLeft to limitRight 
                {
                    startX = transform.position.x;
                    endX = limitRight;
                    movingTime = (endX - startX) / speed;
                    t = 0;
                    while (t < movingTime)
                    {
                        t += Time.deltaTime;
                        float factor = EasyType.MatchedLerpType(lerpType, t / movingTime);
                        Vector3 pos = transform.position;
                        pos.x = Mathf.Lerp(startX, endX, factor);
                        transform.position = pos;
                        yield return null;
                    }

                    t = 0;
                    while (t < movingTime)
                    {
                        t += Time.deltaTime;
                        float factor = EasyType.MatchedLerpType(lerpType, t / movingTime);
                        Vector3 pos = transform.position;
                        pos.x = Mathf.Lerp(endX, startX, factor);
                        transform.position = pos;
                        yield return null;
                    }
                }

            }
            else
            {
                endX = limitRight;
                float movingTime = (endX - startX) / speed;
                float t = 0;
                while (t < movingTime)
                {
                    t += Time.deltaTime;
                    float factor = EasyType.MatchedLerpType(lerpType, t / movingTime);
                    Vector3 pos = transform.position;
                    pos.x = Mathf.Lerp(startX, endX, factor);
                    transform.position = pos;
                    yield return null;
                }

                while (true) //Move from limitRight to limitLeft 
                {
                    startX = transform.position.x;
                    endX = limitLeft;
                    movingTime = (startX - endX) / speed;
                    t = 0;
                    while (t < movingTime)
                    {
                        t += Time.deltaTime;
                        float factor = EasyType.MatchedLerpType(lerpType, t / movingTime);
                        Vector3 pos = transform.position;
                        pos.x = Mathf.Lerp(startX, endX, factor);
                        transform.position = pos;
                        yield return null;
                    }

                    t = 0;
                    while (t < movingTime)
                    {
                        t += Time.deltaTime;
                        float factor = EasyType.MatchedLerpType(lerpType, t / movingTime);
                        Vector3 pos = transform.position;
                        pos.x = Mathf.Lerp(endX, startX, factor);
                        transform.position = pos;
                        yield return null;
                    }
                }
            }
        }
    }
}
