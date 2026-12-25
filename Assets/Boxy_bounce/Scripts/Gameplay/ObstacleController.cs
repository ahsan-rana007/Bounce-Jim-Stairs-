using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleController : MonoBehaviour {


    private Renderer render = null;

    private void Start()
    {
        render = GetComponent<Renderer>();
    }

    /// <summary>
    /// Explode this obstacle
    /// </summary>
	public void Explode()
    {
        Vector3 pos = transform.position + Vector3.up * (render.bounds.size.y / 2f);
        GameManager.Instance.CreateCubeExplodeEffect(pos);
        transform.SetParent(null);
        gameObject.SetActive(false);
    }
    //public void EnableMesh() {

    //    List<MeshRenderer> listChild = GetComponentsInChildren<MeshRenderer>().ToList();
    //    //Disable all child objects
    //    for (int i = 0; i < listChild.Count; i++)
    //    {
    //        //if (listChild[i].gameObject.tag!="obstacle") {
    //        listChild[i].transform.SetParent(null);
    //        listChild[i].gameObject.SetActive(false);
    //        //}
    //    }
    //}
}
