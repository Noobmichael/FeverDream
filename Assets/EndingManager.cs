using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    public AudioSource adSrc;
    public AudioClip alarmSound;
    public AudioSource musicSrc;

    public void RestartGame()
    {
        FindFirstObjectByType<SavingMngr>().ResetSave();
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }

    public void KeepDreamin()
    {
        musicSrc.Play();
        gameObject.SetActive(false);
        adSrc.Stop();
    }

    [ContextMenu("FadeThing")]
    public void ToggleEnd()
    {   
        musicSrc.Stop();
        gameObject.SetActive(true);
        adSrc.PlayOneShot(alarmSound);
        gameObject.GetComponent<CanvasRenderer>().SetAlpha(0f);
        gameObject.GetComponent<Image>().CrossFadeAlpha(1f, 1f, false);
    }
}
