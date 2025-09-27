using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject settings;
    public GameObject mainMenu;
    public GameObject HowToPlay;


    public int nextSceneLoad;
    public int previousSceneLoad;

    public MainMenu (LevelsManger levelsManger)
    {
        nextSceneLoad = levelsManger.nextSceneLoad;
        previousSceneLoad= levelsManger.previousSceneLoad;  
    }

    private void Start()
    {
        settings.SetActive(false);  
        mainMenu.SetActive(true);
        HowToPlay.SetActive(false);

        //load the scene number
        sceneData data = SaveSceneData.LoadScene();
        nextSceneLoad = data.nextSceneLoad;
        previousSceneLoad = data.previousSceneLoad;
    }

    public void Settings()
    {
        settings.SetActive(true);
        mainMenu.SetActive(false);
        HowToPlay.SetActive(false);  
    }

    public void Save()
    {
        settings.SetActive(false);
        mainMenu.SetActive(true);
        HowToPlay.SetActive(false);  
    }

    public void howtoplay()
    {
        HowToPlay.SetActive(true);  
        settings.SetActive(false);
        mainMenu.SetActive(false);

    }

    public void Back()
    {
        HowToPlay.SetActive(false);
        settings.SetActive(false);
        mainMenu.SetActive(true);

    }


    public void play()
    {
        Debug.Log(nextSceneLoad);
        if (nextSceneLoad == 0)
        {
            SceneManager.LoadScene("Level1");
        }
        else
        {
            SceneManager.LoadScene(nextSceneLoad);
        }
    }
}
