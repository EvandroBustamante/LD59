using System.Collections;
using UnityEngine;

public class Platform : MonoBehaviour
{

    public float worldDelay;

    [HideInInspector] public bool canWork = false;

    protected virtual void Start()
    {
        StartCoroutine(WaitWorldDelay());
    }

    public IEnumerator WaitWorldDelay()
    {
        yield return new WaitForSeconds(worldDelay);
        canWork = true;
    }
}
