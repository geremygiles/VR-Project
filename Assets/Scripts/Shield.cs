using UnityEngine;
using UnityEditor;
using System.Collections;

public class Shield : MonoBehaviour
{
    [SerializeField] Transform spawnPoint;

    Rigidbody rb;

    float respawnTime = 5f;

    bool thrown = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandleGrab()
    {
        //StartCoroutine(Respawn());
    }

    public void HandleThrow()
    {
        StartCoroutine(Respawn());
    }

    

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        transform.position = spawnPoint.position;
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        transform.rotation = spawnPoint.rotation;
    }
}
