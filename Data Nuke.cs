using UnityEngine;
using System.IO;

public class DataWiper : MonoBehaviour
{
    // Right-click this script in the Inspector to use this button
    [ContextMenu("NUKE ALL SAVE DATA")]
    public void NukeData()
    {
        // 1. Clear PlayerPrefs (Simple saves)
        PlayerPrefs.DeleteAll();

        // 2. Clear File Saves (JSON/Binary)
        string path = Application.persistentDataPath;
        string[] files = Directory.GetFiles(path);

        foreach (string file in files)
        {
            File.Delete(file);
            Debug.Log("Deleted file: " + file);
        }

        Debug.Log("💥 ALL DATA WIPED. CLEAN SLATE. 💥");
    }
}