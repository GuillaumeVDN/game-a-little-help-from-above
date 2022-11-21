using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    public GameObject PlayerPrefab;
    void Start()
    {
        Instantiate(PlayerPrefab, transform);
    }
}
