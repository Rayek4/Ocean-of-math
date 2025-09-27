using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelsManger : MonoBehaviour
{

    public GameObject player;
    public GameObject gameOverObject, passedObject;

    public int nextSceneLoad;
    public int previousSceneLoad;

    public GameObject pausePage;
    public GameObject pauseButton;
    private GameObject dragController;

    public GameObject AdButton;

    void Start()
    {
        gameOverObject.SetActive(false);
        passedObject.SetActive(false);

        nextSceneLoad = SceneManager.GetActiveScene().buildIndex + 1;
        previousSceneLoad = SceneManager.GetActiveScene().buildIndex - 1;

        dragController = GameObject.FindGameObjectWithTag("DragController");

        Time.timeScale = 1;
          
    }
    private void Update()
    {
        //To save scene number
        if (passedObject.activeInHierarchy == true)
        {
            SaveSceneData.saveScene(this);
        }
        else
        {
            GameObject end = GameObject.FindGameObjectWithTag("END");
            if(end != null)
            {
                nextSceneLoad = 0;
                SaveSceneData.saveScene(this);
                
            }
        }
    }


    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Pause()
    {
        pausePage.SetActive(true);
        pauseButton.SetActive(false);
        dragController.GetComponent<DragController>().enabled = false;
        AdButton.SetActive(false);
        Time.timeScale = 0;
    }

    public void Resume()
    {
        pausePage.SetActive(false);
        pauseButton.SetActive(true);
        dragController.GetComponent<DragController>().enabled = true;
        Time.timeScale = 1; 
        AdButton.SetActive(true);

    }

    

    public void Next()
    {


        if (SceneManager.GetActiveScene().buildIndex == 21) /* < Change this int value to whatever your
                                                                   last level build index is on your
                                                                   build settings */
        {
            Debug.Log("You Completed ALL Levels");

            //Show Win Screen or Somethin.
        }
        else
        {
            //Move to next level
            SceneManager.LoadScene(nextSceneLoad);
            
        }


    }

    public void Back()
    {
        SceneManager.LoadScene(previousSceneLoad);
    }

    public void SaveScene()
    {
        SaveSceneData.saveScene(this);
    }

    public void LoadScene()
    {
        sceneData data = SaveSceneData.LoadScene();

        nextSceneLoad=data.nextSceneLoad;   
        previousSceneLoad=data.previousSceneLoad;
    }


}
