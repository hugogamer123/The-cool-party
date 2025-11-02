using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonTitle : MonoBehaviour
{
    public CanvasGroup IntroScreen;

    private bool fadeIn = false;
    private bool fadeOut = false;
    public Button NewGameButton;
    public Button CreditButton;
    public GameObject CreditPanel;

    private void Update()
    {
        if (fadeIn)
        {
            if(IntroScreen.alpha < 1)
            {
                IntroScreen.alpha += Time.deltaTime;
                if(IntroScreen.alpha > 1)
                {
                    fadeIn = false;
                }
            }
        }

        if (fadeOut)
        {
            if (IntroScreen.alpha >= 1)
            {
                IntroScreen.alpha -= Time.deltaTime;
                if (IntroScreen.alpha == 0)
                {
                    fadeOut = false;
                }
            }
        }
    }
    public void NewGame()
    {
        fadeIn = true;
        Debug.Log("Pressed");
        StartCoroutine(StartIntro());
        NewGameButton.gameObject.SetActive(false);
        CreditButton.gameObject.SetActive(false);
    }

    private IEnumerator StartIntro()
    {
        Debug.Log("Coroutine Started");
        yield return new WaitForSeconds(10);
        Debug.Log("StartingScene");
        SceneManager.LoadScene("Game");
        fadeOut = true;

    }

    public void Credits()
    {
        CreditPanel.gameObject.SetActive(true);
    }

    public void ExitPanel()
    {
        CreditPanel.gameObject.SetActive(false);
    }

}
