using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoysDontCry : MonoBehaviour
{
    public AudioSource Hello;
    public AudioSource Wrong;
    public AudioSource AllGood;
    public AudioSource AllBad;

    public GameObject windowDialog;
    public Text textDialog;
    
    [Multiline(5)] [SerializeField] public string[] message;
    [Multiline(5)] [SerializeField] public string[] message2;
    [Multiline(2)][SerializeField] public string[] message3;
    [Multiline(2)][SerializeField] public string[] message4;
    public int numberDialog = 0;
    //public Button buttonEnd;
    //public GameObject EndFructik;
    public Animator animm;
    //public int priv = 0;
    public GameObject FirstAidObj;





    private void OnTriggerEnter(Collider other)
    {
        //if (numberDialog == message.Length - 1)
        //{
        //    buttonEnd.gameObject.SetActive(false);
        //}
        //else
        //{
        //    if (EndFructik.activeInHierarchy)
        //    {
        //        animm.SetBool("Talk", true);
        //        message = message2;
        //        buttonEnd.gameObject.SetActive(true);
        //        buttonEnd.onClick.AddListener(NextDialog);
        //    }
        //    else
        //    {
        //        animm.SetBool("Talk", true);
        //        buttonEnd.gameObject.SetActive(true);
        //        buttonEnd.onClick.AddListener(NextDialog);
        //    }
        //}


        if (FirstAID.CollTub == 0)
        {
            windowDialog.SetActive(true);
            textDialog.text = message[numberDialog];
            //priv += 1;
            animm.SetBool("Talk", true);
            Hello.Play();
        }
        
        //if (priv > 4) { windowDialog.SetActive(false); }

        if (FirstAID.CollTub < 9 && FirstAID.CollTub > 0)
        {
            windowDialog.SetActive(true);
            textDialog.text = message2[numberDialog];
            //priv += 1;
            animm.SetBool("Angry", true);
            Wrong.Play();
        }

        if (FirstAID.CollTub == 9)
        {
            windowDialog.SetActive(true);
            textDialog.text = message3[numberDialog];
            animm.SetBool("Happy", true);
            Proverka.chet += 1;
            AllGood.Play();
        }
        //if (priv == 5)
        //{
        //    windowDialog.SetActive(true);
        //    textDialog.text = message4[numberDialog];
        //    FirstAidObj.SetActive(false);
        //    animm.SetBool("Angry", true);
        //    Proverka.chetBad += 1;
        //}
    }


    private void OnTriggerExit(Collider collision)
    {
        windowDialog.SetActive(false);
        numberDialog = 0;
        //buttonEnd.onClick.RemoveAllListeners();
        //animm.SetBool("Talk", false);
        animm.SetBool("Angry", false);
        animm.SetBool("Talk", false);
        animm.SetBool("Happy", false);
        Hello.Stop();
        Wrong.Stop();
    }

    


}
