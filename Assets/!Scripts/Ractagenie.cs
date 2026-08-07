using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ractagenie : MonoBehaviour
{
    public static int poradok = 0;
    public static int mistake = 0;

    //public GameObject Rana;
    //public GameObject Blood1;
    //public GameObject Blood2;
    //public GameObject RanaPerek;
    //public GameObject RanaIod;
    public GameObject Podushka;
    public GameObject Bintic;



    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("BintNew"))
        {
            if (poradok == 0)
            {
                Destroy(other.gameObject);
                Bintic.SetActive(true);
                poradok = 1;
                GameObject.Find("Soilder").GetComponent<ObPalata>().Molodechh();
            }
            if (poradok == 2 && poradok == 3)
            {
                GameObject.Find("Soilder").GetComponent<ObPalata>().Angry();
                mistake += 1;
            }
        }

        if (other.CompareTag("Ice"))
        {

            if (poradok == 0 || poradok == 3)
            {
                GameObject.Find("Soilder").GetComponent<ObPalata>().Angry();
                mistake += 1;
            }
            if (poradok == 1)
            {
                poradok = 2;
                GameObject.Find("Soilder").GetComponent<ObPalata>().Molodechh();
            }
        }
        if (other.CompareTag("Podushka"))
        {

            if (poradok == 0 || poradok == 1)
            {
                GameObject.Find("Soilder").GetComponent<ObPalata>().Angry();
                mistake += 1;
            }
            if (poradok == 2)
            {
                Podushka.SetActive(true);
                Destroy(other.gameObject);
                GameObject.Find("Soilder").GetComponent<ObPalata>().MolodechhPod();
                poradok = 3;
            }
        }

        if (other.CompareTag("Tablets"))
        {

            if (poradok == 0 || poradok == 1 || poradok == 2)
            {
                GameObject.Find("Soilder").GetComponent<ObPalata>().AngryPod();
                mistake += 1;
            }
            if (poradok == 3)
            {
                GameObject.Find("Soilder").GetComponent<ObPalata>().GoodEnd();
                poradok = 4;
                Proverka.chet += 1;
            }
        }

    }
    private void OnTriggerExit(Collider collision)
    {
        GameObject.Find("Soilder").GetComponent<ObPalata>().Obnuul();
    }
}
