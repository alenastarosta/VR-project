using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Krovotechenie : MonoBehaviour
{
    //public GameObject windowDialog;
    //public Text textDialog;

    public static int poradok = 0;
    public static int mistake = 0;
    public int mis = 0;


    public GameObject Rana;
    public GameObject Blood1;
    public GameObject Blood2;
    public GameObject RanaPerek;
    public GameObject RanaIod;
    public GameObject SamBintic;
    public GameObject Bintic1;
    public GameObject Bintic2;



    private void OnTriggerEnter(Collider other)
    { 

        if (other.CompareTag("Vatka"))
        {
            if (poradok == 0)
            {
                Blood1.SetActive(false);
                Blood2.SetActive(false);

                poradok = 1;
                GameObject.Find("Bolnoy").GetComponent<Palata1>().Molodechh();
            }
            if (poradok == 2 && poradok == 3)
            {
                GameObject.Find("Bolnoy").GetComponent<Palata1>().Angry();
                mistake += 1;
                mis += 1;
            }
        }

        if (other.CompareTag("Perekis"))
        {
            
            if (poradok == 0 || poradok == 3)
            {
                GameObject.Find("Bolnoy").GetComponent<Palata1>().Angry();
                mistake += 1;
                mis += 1;
            }
            if (poradok == 1)
            {
                Rana.SetActive(false);
                RanaPerek.SetActive(true);
                poradok = 2;
                GameObject.Find("Bolnoy").GetComponent<Palata1>().Molodechh();
            }
        }
        if (other.CompareTag("Iod"))
        {

            if (poradok == 0 || poradok == 1)
            {
                GameObject.Find("Bolnoy").GetComponent<Palata1>().Angry();
                mistake += 1;
                mis += 1;
            }
            if (poradok == 2)
            {
                RanaPerek.SetActive(true);
                RanaIod.SetActive(true);
                GameObject.Find("Bolnoy").GetComponent<Palata1>().Molodechh();
                poradok = 3;
            }
        }

        if (other.CompareTag("Bint"))
        {

            if (poradok == 0 || poradok == 1 || poradok == 2)
            {
                GameObject.Find("Bolnoy").GetComponent<Palata1>().Angry();
                mistake += 1;
                mis += 1;
            }
            if (poradok == 3)
            {
                Destroy(other.gameObject);
                RanaPerek.SetActive(false);
                RanaIod.SetActive(false);
                SamBintic.SetActive(false);
                Bintic1.SetActive(true);
                Bintic2.SetActive(true);
                GameObject.Find("Bolnoy").GetComponent<Palata1>().GoodEnd();
                poradok = 4;
                Proverka.chet += 1;
            }
        }
        
    }
    private void OnTriggerExit(Collider collision)
    {
        GameObject.Find("Bolnoy").GetComponent<Palata1>().Obnuul();
    }
}
