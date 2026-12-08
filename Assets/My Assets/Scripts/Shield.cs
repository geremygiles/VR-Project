using UnityEngine;
using UnityEditor;
using System.Collections;

public class Shield : MonoBehaviour
{
    [SerializeField] Transform spawnPoint;

    [SerializeField] GameObject player;

    [SerializeField] float magToPlayer = 50f;

    Rigidbody rb;

    float respawnTime = 5f;

    bool thrown = false;
    bool grabbed = false;
    bool hitEnemy = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameObject.tag = "Inactive";
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            if (thrown && hitEnemy)
            {
                Debug.Log("trying to return");
                Vector3 towardsPlayer = (player.transform.position - rb.position).normalized;
                float currentSpeed = rb.linearVelocity.magnitude;

                Vector3 newDir = towardsPlayer * currentSpeed;

                rb.linearVelocity = Vector3.MoveTowards(rb.linearVelocity, towardsPlayer, magToPlayer * Time.fixedDeltaTime);

                rb.AddForce(Vector3.up * 2f, ForceMode.Acceleration);
            }
        }
    }

    public void HandleGrab()
    {
        StopAllCoroutines();

        gameObject.tag = "Shield";

        hitEnemy = false;
        thrown = false;
        grabbed = true;
    }

    public void HandleThrow()
    {
        StartCoroutine(Respawn());

        grabbed = false;
        hitEnemy = false;
        thrown = true;
    }

    

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        if (!grabbed)
        {
            transform.position = spawnPoint.position;
            rb.angularVelocity = Vector3.zero;
            rb.linearVelocity = Vector3.zero;

            transform.rotation = spawnPoint.rotation;

            gameObject.tag = "Inactive";

            StartCoroutine(Respawn()); // Loops to ensure the shield never falls out of player's reach infinitely
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            hitEnemy = true;
        }
            
    }
}
