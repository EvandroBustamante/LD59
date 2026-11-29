using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("HERE: " + this.gameObject.scene.name);
        SceneLoaderManager.Instance.TriggerSceneLoad(this.gameObject.scene.name);
    }
}
