using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {

    public static CameraController Instance { private set; get; }

    [Header("Camera Config")]
    [SerializeField] private float smoothTime = 0.5f;

    [Header("Camera References")]
    [SerializeField] private Transform firstStair;


    private Vector3 velocity = Vector3.zero;
    private float originalZDistance = 0;
    private float originalYDistance = 0;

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

    private void Start()
    {
        originalZDistance = transform.position.z - firstStair.position.z;
        originalYDistance = transform.position.y - firstStair.position.y;
    }

    void Update()
    {
        if (PlayerController.Instance.PlayerState == PlayerState.Living)
        {
            float xAmount = (PlayerController.Instance.transform.position - transform.position).x;

            float currentZDistance = transform.position.z - PlayerController.Instance.CurrentStairPos.z;
            float zAmount = originalZDistance - currentZDistance;

            float currentYDistance = transform.position.y - PlayerController.Instance.CurrentStairPos.y;
            float yAmount = originalYDistance - currentYDistance;

            Vector3 targetPos = transform.position + new Vector3(xAmount, yAmount, zAmount);
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothTime);
        }
    }

    //public void MoveToCenter()
    //{
    //    StartCoroutine(MovingToCenter());
    //}

    //IEnumerator MovingToCenter()
    //{
    //    float startX = transform.position.x;
    //    float endX = 0;
    //    float t = 0;
    //    while (t < GameManager.Instance.moveToCenterTime)
    //    {
    //        t += Time.deltaTime;
    //        float factor = t / GameManager.Instance.moveToCenterTime;
    //        Vector3 newPos = transform.position;
    //        newPos.x = Mathf.Lerp(startX, endX, factor);
    //        transform.position = newPos;
    //        yield return null;
    //    }
    //}
}
