using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstAID : MonoBehaviour
{
    public GameObject Tub1;
    public GameObject Tub2;
    public GameObject Tub3;
    public GameObject Tub4;
    public GameObject Tub5;
    public GameObject Tub6;
    public GameObject Tub7;
    public GameObject Tub8;
    public GameObject Tub9;
    //public GameObject TabFalse;
    //public GameObject TabFalse2;
    //public GameObject TabFalseEx;
    //public GameObject TabFalse2Ex;
    public static int CollTub = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tub1"))
        {
            Tub1.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub2"))
        {
            Tub2.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub3"))
        {
            Tub3.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub4"))
        {
            Tub4.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub5"))
        {
            Tub5.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub6"))
        {
            Tub6.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub7"))
        {
            Tub7.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub8"))
        {
            Tub8.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }

        if (other.CompareTag("Tub9"))
        {
            Tub9.SetActive(true);
            Destroy(other.gameObject);
            CollTub += 1;
        }


        // неправильные
        //if (other.CompareTag("TubFalse"))
        //{
        //    if (Tub4.activeSelf) Tub4.SetActive(false);
        //    TabFalse.SetActive(true);
        //    Destroy(other.gameObject);
        //}

        //if (other.CompareTag("TubFalse2"))
        //{
        //    if (Tub6.activeSelf) Tub6.SetActive(false);
        //    TabFalse2.SetActive(true);
        //    Destroy(other.gameObject);
        //}
    }

    
    
}
