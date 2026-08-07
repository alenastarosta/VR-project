using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Proverka : MonoBehaviour
{
    public GameObject windowDialog;
    public GameObject Nachalo;
    public Text textDialog;
    public static int chet =0;
    public int pruv;
    public static int chetBad = 0;
    [Multiline(2)][SerializeField] public string[] message;
    [Multiline(2)][SerializeField] public string[] message2;
    [Multiline(2)][SerializeField] public string[] message3;
    [Multiline(2)][SerializeField] public string[] message4;
    public int numberDialog = 0;
    public AudioSource Happy;

    //public void Nagatie()
    //{
    //    Nachalo.SetActive(false);
    //}

    private void OnTriggerEnter(Collider other)
    {
        pruv = chet;
        //if (chetBad == 0)
        //{
        //    windowDialog.SetActive(true);
        //    textDialog.text = message4[numberDialog];
        //}
        if (chet == 0 || chetBad == 3)
        {
            windowDialog.SetActive(true);
            textDialog.text = message[numberDialog];
        }
        if (chet == 1)
        {
            windowDialog.SetActive(true);
            textDialog.text = message2[numberDialog];
        }
        if (chet == 2)
        {
            windowDialog.SetActive(true);
            textDialog.text = message2[numberDialog];
        }
        if (chet >= 3)
        {
            windowDialog.SetActive(true);
            textDialog.text = message3[numberDialog];
            Happy.Play();
        }
        if (chet == 0)
        {
            windowDialog.SetActive(true);
            textDialog.text = message4[numberDialog];
        }

    }
    private void OnTriggerExit(Collider collision)
    {
        windowDialog.SetActive(false);
        numberDialog = 0;
        Happy.Stop();
        Nachalo.SetActive(false);
    }

}
