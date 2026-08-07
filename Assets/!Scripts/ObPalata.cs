using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObPalata : MonoBehaviour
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

    public AudioSource Hello;
    public AudioSource Wrong;
    public AudioSource AllGood;
    public AudioSource AllBad;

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
       

        if (instruction > 1 && Ractagenie.mistake < 2)
        {
            if (Ractagenie.poradok == 4)
            {
                GoodEnd();
            }
            else
            {
                windowDialog.SetActive(true);
                textDialog.text = message2[numberDialog];
            }

        }
        if (Ractagenie.mistake >= 2 && instruction > 2)
        {
            windowDialog.SetActive(true);
            textDialog.text = message3[numberDialog];
            animm.SetBool("BadEndd", true);
            Proverka.chetBad += 1;
            AllBad.Play();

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


        if (Ractagenie.mistake == 2)
        {
            Destroy(Bolnoy, 9f);
            //Bolnoy.SetActive(false);
            windowDialog.SetActive(false);
        }
    }



    public void Molodechh()
    {
        animm.SetBool("AllRight", true);

        animm.SetBool("Angryy", false);
        animm.SetBool("GoodEndd", false);
        animm.SetBool("Talk", false);

    }
    public void MolodechhPod()
    {
        animm.SetBool("PodAllRight", true);

        animm.SetBool("Angryy", false);
        animm.SetBool("GoodEndd", false);
        animm.SetBool("Talk", false);

    }
    public void Angry()
    {
        animm.SetBool("Angryy", true);

        animm.SetBool("GoodEndd", false);
        animm.SetBool("Talk", false);
        animm.SetBool("AllRight", false);
        Wrong.Play();

    }
    public void AngryPod()
    {
        animm.SetBool("PodAngry", true);

        animm.SetBool("GoodEndd", false);
        animm.SetBool("Talk", false);
        animm.SetBool("AllRight", false);
        Wrong.Play();

    }
    public void GoodEnd()
    {
        animm.SetBool("GoodEndd", true);

        animm.SetBool("Talk", false);
        animm.SetBool("AllRight", false);
        animm.SetBool("Angryy", false);
        animm.SetBool("PodAngry", false);
        animm.SetBool("PodAllRight", false);
        windowDialog.SetActive(true);
        textDialog.text = message4[numberDialog];
        AllGood.Play();
    }
    public void Obnuul()
    {
        
            animm.SetBool("Talk", false);
            animm.SetBool("AllRight", false);
            animm.SetBool("Angryy", false);
        //animm.SetBool("GoodEndd", false);
        //animm.SetBool("PodAngry", false);
        //animm.SetBool("PodAllRight", false);
        Hello.Stop();
        Wrong.Stop();
        
        
    }
}
