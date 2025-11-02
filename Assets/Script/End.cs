using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour
{

    public IEnumerator end()
    {
        yield return new WaitForSeconds(7);
        Debug.Log("Loading Scene");
        SceneManager.LoadScene("Intro");
    }
}
