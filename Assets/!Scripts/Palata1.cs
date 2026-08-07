using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Palata1 : MonoBehaviour
{
    public GameObject windowDialog;
    public Text textDialog;

    [Multiline(2)][SerializeField] public string[] message;
    [Multiline(2)][SerializeField] public string[] message2;
    [Multiline(2)][SerializeField] public string[] message3;
    [Multiline(2)][SerializeField] public string[] message4;
    public int numberDialog = 0;
    //public Button buttonEnd;
    //public GameObject EndFructik;
    public Animator animm;
    public GameObject Bolnoy;
    public int instruction = 0;
    public AudioSource Zloy;
    public AudioSource Happy;
    public AudioSource Hello;
    public AudioSource AllBasd;


    private void Start()
    {
        animm.SetBool("Talk", false);
    }


    private void OnTriggerEnter(Collider other)
    {
        


        if (instruction < 1)
        {
            windowDialog.SetActive(true);
            textDialog.text = message[numberDialog];
            animm.SetBool("Talk", true);
            Hello.Play();

        }

        if (instruction > 1 && Krovotechenie.mistake < 2)
        {
            if (Krovotechenie.poradok == 4)
            {
                GoodEnd();
            }
            else
            {
                windowDialog.SetActive(true);
                textDialog.text = message2[numberDialog];
            }

        }
        if (Krovotechenie.mistake >= 2 && instruction > 2)
        {
            windowDialog.SetActive(true);
            textDialog.text = message3[numberDialog];
            animm.SetBool("EndBad", true);
            Proverka.chetBad += 1;
            AllBasd.Play();

        }

        

        //if (priv > 4) { windowDialog.SetActive(false); }


    }


    private void OnTriggerExit(Collider collision)
    {
        Obnuul();
        instruction++;
        windowDialog.SetActive(false);
        numberDialog = 0;
        //buttonEnd.onClick.RemoveAllListeners();
        animm.SetBool("Talk", false);
        //animm.SetBool("Angry", false);
        //animm.SetBool("Talk", false);
        //animm.SetBool("Happy", false);
        if (Krovotechenie.mistake == 2)
        {
            Destroy(Bolnoy, 9f);
            //Bolnoy.SetActive(false);
            windowDialog.SetActive(false);
        }
    }

    

    public void Molodechh()
    {
        animm.SetBool("Molodech", true);

        animm.SetBool("Angryy", false);
        animm.SetBool("EndGood", false);
        animm.SetBool("Talk", false);

    }
    public void Angry()
    {
        animm.SetBool("Angryy", true);

        animm.SetBool("EndGood", false);
        animm.SetBool("Talk", false);
        animm.SetBool("Molodech", false);
        Zloy.Play();

    }
    public void GoodEnd()
    {
        animm.SetBool("EndGood", true);

        animm.SetBool("Talk", false);
        animm.SetBool("Molodech", false);
        animm.SetBool("Angryy", false);
        windowDialog.SetActive(true);
        textDialog.text = message4[numberDialog];
        Happy.Play();
    }
    public void Obnuul()
    {
        animm.SetBool("Talk", false);
        animm.SetBool("Molodech", false);
        animm.SetBool("Angryy", false);
        animm.SetBool("EndGood", false);
    }


}
