using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UiSceneLoader : MonoBehaviour
{
    public string levelName;
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            SceneManager.LoadScene(levelName);
        }
    }
}
