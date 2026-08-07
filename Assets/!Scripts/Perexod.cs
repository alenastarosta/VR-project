using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Perexod : MonoBehaviour
{
    // Start is called before the first frame update
    public void LoadGame(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
