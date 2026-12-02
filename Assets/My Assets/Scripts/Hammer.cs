using UnityEngine;
using UnityEditor;
using System.Collections;
using UnityEngine.InputSystem;

public class Hammer : MonoBehaviour
{
    //[SerializeField] Transform spawnPoint;

    [SerializeField] GameObject playerLeftHand;
    [SerializeField] GameObject playerRightHand;

    GameObject recallHand;

    public InputActionReference leftTrigger;
    public InputActionReference rightTrigger;

    Rigidbody rb;

    Vector3 startPos;
    Quaternion startRot;

    float recallBaseTime = .5f;
    float recallTime;
    float recallTicker = 0f;

    float rotateTime = 1f;

    bool canRecall = true;
    bool recall = false;

    private void OnEnable()
    {
        if (leftTrigger != null && rightTrigger != null)
        {
            leftTrigger.action.Enable();
            rightTrigger.action.Enable();
            leftTrigger.action.performed += HandleLeftTriggerPressed;
            rightTrigger.action.performed += HandleRightTriggerPressed;
        }
    }

    private void OnDisable()
    {
        if (leftTrigger != null && rightTrigger != null)
        {
            leftTrigger.action.performed -= HandleLeftTriggerPressed;
            rightTrigger.action.performed -= HandleRightTriggerPressed;
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameObject.tag = "Inactive";
    }

    private void FixedUpdate()
    {
        if (recall)
        {
            recallTicker += Time.deltaTime;
            Vector3 newPos = Vector3.Lerp(startPos, recallHand.transform.position, recallTicker / recallTime);
            rb.linearVelocity = (newPos - rb.position) / Time.fixedDeltaTime;

            Vector3 awayFromPlayer = transform.position - recallHand.transform.position;

            Quaternion targetRot = Quaternion.LookRotation(awayFromPlayer);

            transform.rotation = Quaternion.Slerp(startRot, targetRot, recallTicker / rotateTime);

            transform.Rotate(0f, 0f, 90f);

            //transform.LookAt(newPos);
            //transform.Rotate(0f, 180f, 0f);

            if (recallTicker >= recallTime)
            {
                ResetHammer();
            }
        }  
        //else if (!canRecall)
        //{

        //}
    }

    private void ResetHammer()
    {
        recall = false;
        recallTicker = 0;

        rb.useGravity = true;
    }

    public void HandleGrab()
    {
        //StartCoroutine(Respawn());
        ResetHammer();
        gameObject.tag = "Hammer";
    }

    public void HandleThrow()
    {
        canRecall = true;
        ResetHammer();
        //StartCoroutine(Respawn());
    }

    private void HandleLeftTriggerPressed(InputAction.CallbackContext _)
    {
        if (rb.linearVelocity.magnitude < 0.1f) canRecall = true;
        Recall(playerLeftHand);
    }

    private void HandleRightTriggerPressed(InputAction.CallbackContext _)
    {
        if (rb.linearVelocity.magnitude < 0.1f) canRecall = true;
        Recall(playerRightHand);
    }

    public void Recall(GameObject hand)
    {
        if (!canRecall) return;

        recallHand = hand;

        //recallTime = recallBaseTime * Vector3.Distance(recallHand.transform.position, transform.position);

        recallTime = recallBaseTime * Mathf.Sqrt(Vector3.Distance(recallHand.transform.position, transform.position));

        startPos = transform.position;
        startRot = transform.rotation;
        
        recall = true;
        canRecall = false;

        rb.useGravity = false;
    }

    

    //private IEnumerator Respawn()
    //{
    //    yield return new WaitForSeconds(respawnTime);

    //    transform.position = spawnPoint.position;
    //    rb.angularVelocity = Vector3.zero;
    //    rb.linearVelocity = Vector3.zero;

    //    transform.rotation = spawnPoint.rotation;

    //    gameObject.tag = "Inactive";
    //}
}
