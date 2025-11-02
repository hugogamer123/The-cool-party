using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTrigger : MonoBehaviour
{

    public Ending ending;
    public GameObject BeforeHouse;
    public GameObject AfterHouse;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            BeforeHouse.SetActive(false);
            AfterHouse.SetActive(true);
            ending.StartEnding();
        }
    }
}
