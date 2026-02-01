using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SwipeAndTapManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float tapDetectionThreshold = 0.2f;
    [SerializeField] private LayerMask enemyLayerMask;
    [SerializeField] private LineRenderer swipeLineRenderer;
    [Header("References")]
    [SerializeField] private game_maneger gameManager;

    float swipeAngle = 0;   

    private Vector2 touchStartPosition;
    private bool isTouching = false;
    private float touchStartTime;


    [Header("Sounds")]
    public AudioSource stab_Sound;
    public AudioSource good_Gost_Relece_Sound;


    public AudioSource Save_Good_Spiret;
    private void Awake()
    {
        Time.timeScale = 1.0f;
        swipeLineRenderer.positionCount = 0;
    }
    private void Update()
    {
        if (Input.touchCount <= 0) return;
        Touch currentTouch = Input.GetTouch(0);
        switch (currentTouch.phase)
        {
            case TouchPhase.Began:
                HandleTouchBegan(currentTouch.position);
                break;
            case TouchPhase.Moved:
                HandleTouchMoved(currentTouch.position);
                stab_Sound.Play();
                break;
            case TouchPhase.Ended:
                HandleTouchEnded(currentTouch.position);
                break;
        }
    }
    private void HandleTouchBegan(Vector2 screenPosition)
    {
        touchStartPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        touchStartTime = Time.time;
        isTouching = true;
        Vector2 tapEndPosition = touchStartPosition;
        float distance = Vector2.Distance(tapEndPosition, Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position));
        if (distance < tapDetectionThreshold)
        {
            PerformTapAction(tapEndPosition);
        }
    }
    private void HandleTouchMoved(Vector2 screenPosition)
    {
        Vector2 currentWorldPos = Camera.main.ScreenToWorldPoint(screenPosition);
        swipeLineRenderer.positionCount = 2;
        swipeLineRenderer.SetPosition(0, touchStartPosition);
        swipeLineRenderer.SetPosition(1, currentWorldPos);
    }
    private void HandleTouchEnded(Vector2 screenPosition)
    {
        Vector2 endPosition = Camera.main.ScreenToWorldPoint(screenPosition);
        Vector2 swipeVector = endPosition - touchStartPosition;

        if (swipeVector.magnitude < 0.1f)
        {
            PerformTapAction(endPosition);
            swipeLineRenderer.positionCount = 0;
            isTouching = false;
            return;
        }

         swipeAngle = Vector2.SignedAngle(Vector2.right, swipeVector);

        RaycastHit2D hit = Physics2D.Linecast(touchStartPosition, endPosition, enemyLayerMask);
        if (hit.collider != null)
        {
            GameObject enemy = hit.collider.gameObject;
            EnemyScript enemyScript = enemy.GetComponent<EnemyScript>();
            if (enemyScript != null)
            {
                ProcessEnemyHit(enemy, enemyScript, swipeAngle);
            }
        }

        swipeLineRenderer.positionCount = 0;
        isTouching = false;
    }
    private void PerformTapAction(Vector2 tapPosition)
    {
        RaycastHit2D hit = Physics2D.Raycast(tapPosition, Vector2.zero, 0f, enemyLayerMask);
        if (hit.collider != null)
        {
            GameObject enemy = hit.collider.gameObject;
            EnemyScript enemyScript = enemy.GetComponent<EnemyScript>();
            if (enemyScript != null)
            {
                switch (enemyScript.type)
                {
                    case Enemy_type.firend:
                        Save_Good_Spiret.Play();
                        gameManager.AddScore(15);
                        KillEnemy(enemy);
                        break;

                }
            }
        }
    }
    private void ProcessEnemyHit(GameObject enemy, EnemyScript enemyScript, float swipeAngle)
    {
        switch (enemyScript.type)
        {
            case Enemy_type.enemy:
                bool isSliced = enemyScript.GetSlice(swipeAngle);
                if (isSliced)
                {
                    gameManager.AddScore(10);
                    KillEnemy(enemy);
                }
                else
                {
                    enemyScript.MoveSpeed += 0.5f;
                }
                break;

            case Enemy_type.Reproducible:
                bool isReproducibleSliced = enemyScript.GetSlice(swipeAngle);
                if (isReproducibleSliced)
                {
                    gameManager.AddScore(15);
                    gameManager.Add_Gost_Kids(enemy.transform);
                    KillEnemy(enemy);
                  
                }
                else
                {
                    enemyScript.MoveSpeed += 0.5f;
                }
                break;
            case Enemy_type.firend:
                gameManager.LostOneLife();
                KillEnemy(enemy);
                break;
            case Enemy_type.boos:
                Debug.Log("Boss sliced? (Not implemented)");
                break;
        }
    }
    private void KillEnemy(GameObject enemy)
    {
        if (enemy == null) return;
        
        Destroy(enemy);
    }
   
}