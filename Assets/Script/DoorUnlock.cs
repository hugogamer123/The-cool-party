using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorUnlock : MonoBehaviour
{
    [SerializeField] private Collider2D doorcollison;
    public void UnlockDoor()
    {
        doorcollison.enabled = false;
    }
}
