using DG.Tweening;
using System.Collections;
using UnityEngine;
using FMODUnity;
using UnityEngine.InputSystem.Editor;


[RequireComponent(typeof(StudioEventEmitter))]
public class MovingPlatform : Platform
{
    public float rotationSpeed;
    public Transform pointA;
    public Transform pointB;
    public float speed;
    public bool isPlatform;
    public bool activateOnStep = false;

    private bool goingA = false;
    private bool playerOnIt = false;
    private Transform currentTarget;
    private Vector3 initialPosition;


    private void Awake()
    {
        transform.localScale = new Vector3(1f, 1f, 1f);

        initialPosition = transform.position;
        StartCoroutine(DelayStart());

        if (!activateOnStep) playerOnIt = true;
    }

    protected override void Start()
    {
        base.Start();
        PlayerCharacter.Instance.OnPlayerRespawn.AddListener(ResetPositionOnRespawn);
    }

    private void OnDisable()
    {
        PlayerCharacter.Instance.OnPlayerRespawn.RemoveListener(ResetPositionOnRespawn);
    }

    private void OnDestroy()
    {
        PlayerCharacter.Instance.OnPlayerRespawn.RemoveListener(ResetPositionOnRespawn);
    }

    private void Update()
    {
        if (canWork && playerOnIt)
        {
            if (goingA)
            {
                currentTarget = pointA;

                if (Vector3.Distance(transform.position, pointA.position) < 0.15f)
                {
                    goingA = false;

                    if (activateOnStep) playerOnIt = false;
                }
            }
            else if (!goingA)
            {
                currentTarget = pointB;

                if(Vector3.Distance(transform.position, pointB.position) < 0.15f)
                {
                    goingA = true;
                }
            }

            transform.position = Vector3.MoveTowards(transform.position, currentTarget.transform.position, speed * Time.deltaTime);
        }

    }

    private void ResetPositionOnRespawn()
    {
        if (activateOnStep)
        {
            transform.position = pointA.transform.position;
            currentTarget = pointB;
            goingA = false;
            playerOnIt = false;
        }
        else
        {
            transform.position = initialPosition;
            goingA = false;
            canWork = false;
            StartCoroutine(WaitWorldDelay());
        }
    }

    private IEnumerator DelayStart()
    {
        yield return new WaitForSeconds(0.5f);

        if (isPlatform)
        {
            /*AudioManager.Instance.PlayMovingPlatform(gameObject);
        }
        else
        {
            AudioManager.Instance.PlayMovingSaw(gameObject);*/
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.GetComponent<PlayerCharacter>().GetIsGrounded())
        {
            collision.transform.SetParent(this.transform);

            if (activateOnStep) playerOnIt = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
