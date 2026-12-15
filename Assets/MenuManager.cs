using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public GameObject credits;
    public void StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }

    public void DisplayCredits()
    {
        credits.SetActive(true);
        credits.GetComponent<CanvasRenderer>().SetAlpha(0f);
        credits.GetComponent<Image>().CrossFadeAlpha(1f, 0.5f, false);
    }
}
