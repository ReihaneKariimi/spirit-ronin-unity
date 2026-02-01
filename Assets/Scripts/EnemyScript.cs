using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Enemy_type
{
    Reproducible, firend, enemy, boos
};

public class EnemyScript : MonoBehaviour
{
    public Enemy_type type;

    [Header("Slice Settings")]
    public float Desrection_main = 0f;
    public float Desction_max = 22.5f;

    [Header("Movement")]
    public float MoveSpeed = 3f;

    [Header("Target")]
    public Transform target; 

    private Vector2 originalPosition;

    public game_maneger game_Maneger;

    void Start()
    {
        originalPosition = transform.position;

        if (target == null)
        {
            GameObject door = GameObject.FindGameObjectWithTag("Door");
            if (door != null)
                target = door.transform;
        }
    }

    void Update()
    {
        if (target == null) return;

        Vector2 direction = (target.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            MoveSpeed * Time.deltaTime
        );
    }

    public bool GetSlice(float angle)
    {
        if (angle <= Desction_max && angle >= Desrection_main)
            return true;

        return false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Door"))
        {
            if (type != Enemy_type.firend)
            {
                game_Maneger.LostOneLife();
                Destroy(gameObject);
            }
        }
    }
}
