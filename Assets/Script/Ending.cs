using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    public Animator animator;
    public AudioSource Endingsound;
    public AudioSource Themesound;
    public Animator MonsterAnim;
    public GameObject BeforeHouse;
    public GameObject AfterHouse;
    public GameObject Player;
    public InputSystem InputSystem;
    public End end;
    //BeforeHouse lights
    public Light2D beforeGlobalLight;
    public Light2D beforePlayerLight;
    public Light2D beforeMonsterLight;
    //AfterHouse lights
    public Light2D afterGlobalLight;
    public Light2D afterPlayerLight;
    public Light2D afterMonsterLight;
    public void StartEnding()
    {
        InputSystem.CanMove = false;
        animator.SetBool("Ending", true);
        Themesound.Stop();
        Endingsound.Play();
        beforeGlobalLight.gameObject.SetActive(false);
        beforePlayerLight.gameObject.SetActive(false);
        beforeMonsterLight.gameObject.SetActive(false);

        afterGlobalLight.gameObject.SetActive(true);
        afterPlayerLight.gameObject.SetActive(true);
        afterMonsterLight.gameObject.SetActive(true);

        MonsterAnim.SetBool("Iswalk", true);


    }

    public void OnAnimEnd()
    {
        StartCoroutine(end.end());
        BeforeHouse.SetActive(false);
        AfterHouse.SetActive(false);
        Player.SetActive(false);
  
    }

}
