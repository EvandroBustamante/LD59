using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseSceneSetup : MonoBehaviour
{
    private const string PersistentSceneName = "BaseScene";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadPersistentScene()
    {
        SceneManager.sceneLoaded += CheckForLoadingBaseScene;
    }

    private static void CheckForLoadingBaseScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Menu") return;
        if (scene.name == PersistentSceneName) return;
        if (SceneManager.GetSceneByName(PersistentSceneName).isLoaded) return;

        if (!SceneManager.GetSceneByName(PersistentSceneName).IsValid())
        {
            SceneManager.LoadScene(PersistentSceneName, LoadSceneMode.Additive);
        }
    }
}
