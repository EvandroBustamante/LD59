using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseSceneSetup : MonoBehaviour
{
    private const string PersistentSceneName = "BaseScene";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadPersistentScene()
    {
        if (!SceneManager.GetSceneByName(PersistentSceneName).IsValid())
        {
            SceneManager.LoadScene(PersistentSceneName, LoadSceneMode.Additive);
        }
    }
}
