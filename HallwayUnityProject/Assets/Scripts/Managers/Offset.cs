using System.Collections;
using UnityEngine;

public class Offset : MonoBehaviour
{
    public GameObject mainCamera;
    public GameObject cameraOffset;
    public float resetDelay;

    void Start()
    {
        //StartCoroutine(ResetPosition(resetDelay));
    }
    void Update()
    {
       // Debug.Log("Local: " + mainCamera.transform.localPosition.x + " Global: " + mainCamera.transform.position.x);
    }

    public void ResetTransform(){
        StartCoroutine(ResetTransform(0f));
    }

    private void ResetPosition()
    {
        cameraOffset.transform.localPosition = -mainCamera.transform.localPosition;
    }
    private void ResetRotation(){
        Vector3 camRot = mainCamera.transform.localEulerAngles;
        cameraOffset.transform.localEulerAngles = new Vector3(0f, -camRot.y, 0f);
    }

    private IEnumerator ResetTransform(float delay)
    {
        yield return new WaitForSeconds(delay);
        ResetRotation();
        yield return new WaitForSeconds(0.5f);
        ResetPosition();
    }
}