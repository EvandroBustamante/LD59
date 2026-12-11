using DG.Tweening.Core.Easing;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderManager : MonoBehaviour
{
    public static SceneLoaderManager Instance { get; private set; }

    public string baseSecene;
    public string[] sceneNamesList;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        //StartCoroutine(StartSetup());
        Scene activeScene = SceneManager.GetActiveScene();
        PlayerCharacter player = FindAnyObjectByType<PlayerCharacter>();
        Chunk[] allChunks = FindObjectsByType<Chunk>();
        Chunk activeChunk = null;

        foreach (Chunk chunk in allChunks)
        {
            if (chunk.gameObject.scene == activeScene)
            {
                activeChunk = chunk;
            }
        }

        //Bandaid fix just for the scene loader to not screw up the old level. DELETE LATER.
        if(activeScene.name == "Level")
        {
            activeChunk = GameObject.Find("Chunk").GetComponent<Chunk>();
        }

        if (player && activeChunk)
        {
            player.UpdateCurrentChunk(activeChunk);
            player.transform.position = activeChunk.respawnPoint.transform.position;
        }

        //BANDAID FIX TO KEEP OLD CAMERA SIZE FOR THE OLD LEVEL. DELETE LATER:
        if (activeScene.name == "Tutorial" || activeScene.name == "Level")
        {
            FindAnyObjectByType<Camera>().orthographicSize = 1.08f;
        }
        else
        {
            FindAnyObjectByType<Camera>().orthographicSize = 1.832f;
        }
    }

    //private IEnumerator StartSetup()
    //{
    //    Scene activeScene = SceneManager.GetActiveScene();
    //    PlayerCharacter player = FindAnyObjectByType<PlayerCharacter>();
    //    Chunk[] allChunks = FindObjectsByType<Chunk>();
    //    Chunk activeChunk = null;

    //    foreach (Chunk chunk in allChunks)
    //    {
    //        if (chunk.gameObject.scene == activeScene)
    //        {
    //            activeChunk = chunk;
    //        }
    //    }

    //    if (player && activeChunk)
    //    {
    //        player.UpdateCurrentChunk(activeChunk);
    //        player.StartCoroutine(player.RespawnPlayer());
    //    }
    //}

    private IEnumerator LoadScene(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        yield return new WaitUntil(() => SceneManager.GetSceneByName(sceneName).isLoaded);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
    }

    private IEnumerator LoadNeighbourScenes(string sceneName)
    {
        for (int i = 0; i < sceneNamesList.Length; i++)
        {
            if (sceneNamesList[i] == sceneName)
            {
                if (i + 1 < sceneNamesList.Length && sceneNamesList[i + 1] != null)
                {
                    if(!SceneManager.GetSceneByName(sceneNamesList[i + 1]).isLoaded)
                        SceneManager.LoadSceneAsync(sceneNamesList[i + 1], LoadSceneMode.Additive);
                }

                if (i - 1 >=0 && sceneNamesList[i - 1] != null)
                {
                    if (!SceneManager.GetSceneByName(sceneNamesList[i - 1]).isLoaded)
                        SceneManager.LoadSceneAsync(sceneNamesList[i - 1], LoadSceneMode.Additive);
                }

                if (i - 2 >= 0 && sceneNamesList[i - 2] != null)
                {
                    if(SceneManager.GetSceneByName(sceneNamesList[i - 2]).isLoaded)
                        SceneManager.UnloadSceneAsync(sceneNamesList[i + 1]);
                }
                break;
            }
        }

        yield return new WaitUntil(() => SceneManager.GetSceneByName(sceneName).isLoaded);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
    }

    public void TriggerSceneLoad(string currentScene)
    {
        StartCoroutine(LoadNeighbourScenes(currentScene));
    }
}
