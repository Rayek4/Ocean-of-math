using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class sceneData
{

    public int nextSceneLoad;
    public int previousSceneLoad;
    

    public sceneData (LevelsManger levelsManger)
    {
        nextSceneLoad=levelsManger.nextSceneLoad;
        previousSceneLoad=levelsManger.previousSceneLoad;   
    }
        
}
