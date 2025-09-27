using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;


public static class SaveSceneData
{
    public static void saveScene(LevelsManger levelsManger)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/scene.RK";
        FileStream stream = new FileStream(path, FileMode.Create);

        sceneData data = new sceneData(levelsManger);

        formatter.Serialize(stream, data);
        stream.Close();
    }


    public static sceneData LoadScene()
    {
        string path = Application.persistentDataPath + "/scene.RK";

        if(File.Exists(path))
        {
            BinaryFormatter formatter=new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            sceneData data=formatter.Deserialize(stream)as sceneData;
            stream.Close(); 
            return data;
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
            return null;
        }
    }
}
