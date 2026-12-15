using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] Animator animator;

    private PauseManager pauseManager;
    private GameManager gameManager;
    CapsuleCollider collider;

    bool alive = true;

    float moveSpeed = 1.0f;

    float despawnTime = 3f;

    public Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseManager = FindAnyObjectByType<PauseManager>();
        gameManager = FindAnyObjectByType<GameManager>();
        collider = GetComponent<CapsuleCollider>();

        animator.SetFloat("moveSpeed", moveSpeed * 0.25f);
        animator.SetTrigger("Run");
    }

    private void FixedUpdate()
    {
        if (alive && !pauseManager.IsPaused)
        {
            transform.LookAt(target.position);
            transform.rotation =  Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            transform.position = Vector3.MoveTowards(transform.position, target.position, Time.deltaTime * moveSpeed);
            transform.position = new Vector3(transform.position.x, 0, transform.position.z);
        }

        if (Vector3.Distance(transform.position, target.position) < 2f)
        {
            StartCoroutine(DamagePlayer());
        }

        animator.SetFloat("moveSpeed", pauseManager.IsPaused ? 0 : moveSpeed * 0.25f); 
    }

    private IEnumerator DamagePlayer()
    {
        animator.SetTrigger("Attack");
        moveSpeed = 0;

        yield return new WaitForSeconds(2f);

        if (Vector3.Distance(transform.position, target.position) < 2f)
        {
            gameManager.DecrementHealth();

            FindAnyObjectByType<EnemySpawner>().enemyDie?.Invoke();

            Destroy(gameObject);
        }

        else
        {
            moveSpeed = 1;
            animator.SetTrigger("Run");
        }
            
    }

    private void OnCollisionEnter(Collision collision)
    {
        if ((collision.gameObject.CompareTag("Shield") || collision.gameObject.CompareTag("Hammer")) && !pauseManager.IsPaused)
        {
            if (collision.rigidbody.linearVelocity.magnitude > 2f) Die();
        }
    }

    private void Die()
    {
        StopAllCoroutines();
        gameManager.IncrementScore();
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
