using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject placePrefabs;
    private GameObject first;
    private GameObject second;


    void Start()
    {
        createPlaceStart();
    }

    private void createPlaceStart()
    {
        Vector3 startposion = new Vector3(-3.1f, 0, 0);
        Quaternion rotation = Quaternion.identity;
        first = Instantiate(placePrefabs, startposion, rotation);

        Vector3 secondPosion = first.transform.position + new Vector3(0, 0, 100f);
        second = Instantiate(placePrefabs, secondPosion, rotation);
    }

    public void nextStepPlace()
    {
        Destroy(first);
        first = second;
        Vector3 secondPosion = first.transform.position + new Vector3(0, 0, 100f);
        Quaternion rotation = Quaternion.identity;
        second= Instantiate(placePrefabs,secondPosion, rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
