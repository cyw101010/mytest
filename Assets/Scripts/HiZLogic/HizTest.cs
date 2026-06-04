using System.Collections;
using System.Collections.Generic;
using HiZLogic;
using UnityEngine;

public class HizTest : MonoBehaviour
{
    public GameObject[] gameObjects;
    public int createCount = 200;
    public Transform tsProvit;
    public bool reCreate = false;
    public bool handleClear = false;
    private HiZDataGenerater hiZDataGenerater;
    // Start is called before the first frame update
    void Start()
    {
        hiZDataGenerater = GetComponent<HiZDataGenerater>();
        HandleCreate();
        Debug.Log($"HizTest.Start");
    }

    private void HandleCreate()
    {
        if (gameObjects == null || tsProvit == null)
        {
            return;
        }
        for (int i = 0; i < createCount; i++)
        {
            var theIndex = Random.Range(0, gameObjects.Length);
            var theGo = GameObject.Instantiate(gameObjects[theIndex], transform); //Random.Range()
            var theX = Random.Range(-7f, 7f);
            var theY = Random.Range(-6f, 6f);
            var theZ = Random.Range(-6f, 6f);
            theGo.transform.localPosition = tsProvit.localPosition + new Vector3(theX, theY, theZ);
            theGo.gameObject.SetActive(true);
        }
        
        hiZDataGenerater.SetCollectDirty();
    }

    // Update is called once per frame
    void Update()
    {
        if (reCreate)
        {
            HandleCreate();
            reCreate = false;
        }

        if (handleClear)
        {
            hiZDataGenerater.SetCollectDirty(true);
            handleClear = false;
        }
    }
}
