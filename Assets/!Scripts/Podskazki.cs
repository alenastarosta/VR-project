using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Podskazki : MonoBehaviour
{
    [SerializeField] private List<GameObject> descriptions;

    public void ShowDescription(int index)
    {
        descriptions[index].SetActive(true);
    }
    public void HideDescription(int index)
    {
        descriptions[index].SetActive(false);
    }
}
