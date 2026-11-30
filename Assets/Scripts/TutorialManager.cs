using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable] public struct TutorialBlock
{
    string name;
    Vector3 Startposition;
    Vector3 Endposition;
}


public class TutorialManager : MonoBehaviour
{
    [SerializeField] GameManager manager;

    [SerializeField] public List<TutorialBlock> tutorials;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameManager.Instance;
        tutorials = new List<TutorialBlock>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
