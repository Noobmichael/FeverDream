using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class NPCManager : MonoBehaviour
{
    public Canvas canvas;
    public TextMeshProUGUI dialText;
    public Transform player;
    public GameObject button;
    public string text;
    public bool canText = true;
    public AudioClip talkSFX;
    public AudioSource adSrc;

    void Update()
    {
        float distance = Vector3.Distance(player.transform.position, transform.position);

        if (distance < 5)
        {
            button.SetActive(true);
        } else if (distance > 5)
        {
            button.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.E) && distance < 5)
        {
            StartTyping();
        }
    }

    public IEnumerator startTyping(string WhatToType)
    {
        dialText.text = WhatToType;
        dialText.ForceMeshUpdate();
        int TotalVisibleLEtters = dialText.textInfo.characterCount;
        for (int i = 0; i <= TotalVisibleLEtters; i++)
        {
            dialText.maxVisibleCharacters = i;
            adSrc.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            adSrc.PlayOneShot(talkSFX);
            yield return new WaitForSeconds(UnityEngine.Random.Range(0.03f, 0.07f));
        }
    }

    public void StartTyping()
    {
        if (canText)
        {
        canText = false;
        StartCoroutine(startTyping(text));
        }
    }
}
