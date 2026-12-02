using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] Animator animator;

    CapsuleCollider collider;

    bool alive = true;

    float moveSpeed = 1.0f;

    float despawnTime = 3f;

    public Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<CapsuleCollider>();

        animator.SetFloat("moveSpeed", moveSpeed * 0.25f);
        animator.SetTrigger("Run");
    }

    private void FixedUpdate()
    {
        if (alive)
        {
            transform.LookAt(target.position);
            transform.position = Vector3.MoveTowards(transform.position, target.position, Time.deltaTime * moveSpeed);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Shield") || collision.gameObject.CompareTag("Hammer"))
        {
            Die();
        }
    }

    private void Die()
    {
        alive = false;
        animator.SetTrigger("Die");
        collider.enabled = false;
        StartCoroutine(Despawn());
    }

    private IEnumerator Despawn()
    {
        yield return new WaitForSeconds(despawnTime);

        FindAnyObjectByType<EnemySpawner>().enemyDie?.Invoke();

        Destroy(gameObject);
    }
}
