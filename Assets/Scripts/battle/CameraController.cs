using System.Collections;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    // i think here i need something like a global turn tracker
    // and then with the global turn tracker the camera should...
    // tween to whatever position it should be at

    // eg default and turn 00 camera is always at the enemy
    // and then camera tweens to different characters in turn order
    // oh and i also need different cameras for party character selection...
    // entire party view, and attacking view

    [Header("References")]
    public BattleHandler battleHandler;

    [Header("Parameters")]
    public float tweenSpeed;



    private Vector3[,] turnCameras =
    {

    { new Vector3(3.31195116f,3.95155191f,-10.1362276f), // placeholder camera for EntityID 0
    new Vector3(17.2241669f,349.102631f,1.78772007e-06f) },

    { new Vector3(11.1616602f, 1.43917811f, -12.6765585f), // EntityID 1
    new Vector3(3.26585078f, 322.769714f, -0.000438912102f) },

    { new Vector3(5.99599981f,1.35000002f,-13.6750002f), // EntityID 2
     new Vector3(3.26584721f,341.882996f,0f)},

    { new Vector3(1.65415895f,1.40748942f,-13.791523f), // EntityID 3
    new Vector3(7.94232512f,349.962097f,-1.19608403e-05f) },

    { new Vector3(-2.8590827f,1.32599068f,-13.9477167f), // EntityID 4
    new Vector3(4.84832335f,359.587738f,-1.73928365e-05f) }


    };

    private Vector3[] targetSelection = { new Vector3(1.0501076f, 1.81576025f, -5.87629223f), new Vector3(1.06678867f, 177.902817f, -2.41599773e-05f) };


    private Coroutine cameraTween;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private bool start = true;
    public void turnCameraSwitch()
    {
        if (start)
        {
            transform.position = turnCameras[battleHandler.currentTurn, 0];
            transform.rotation = Quaternion.Euler(turnCameras[battleHandler.currentTurn, 1]);
            start = false;
        }
        else
        {
            if (cameraTween != null)
            {
                StopCoroutine(cameraTween);
            }

            cameraTween = StartCoroutine(tweenCameraEnum(turnCameras[battleHandler.currentTurn, 0], Quaternion.Euler(turnCameras[battleHandler.currentTurn, 1]), tweenSpeed));
        }
        
    }


    public void TargetSelectionSwitch()
    {
        if (cameraTween != null)
        {
            StopCoroutine(cameraTween);
        }

        cameraTween = StartCoroutine(tweenCameraEnum(targetSelection[0], Quaternion.Euler(targetSelection[1]), tweenSpeed));
    }

    public void DeathOfEnemy()
    {
        cameraTween = StartCoroutine(tweenCameraEnum(turnCameras[0, 0], Quaternion.Euler(turnCameras[0, 1]), tweenSpeed));
    }


    private IEnumerator tweenCameraEnum(Vector3 targetPos, Quaternion targetRot, float duration)
    {
        Vector3 currentPos = transform.position;
        Quaternion currentRot = transform.rotation;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(currentPos, targetPos, t);
            transform.rotation = Quaternion.Slerp(currentRot, targetRot, t);

            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = targetRot;
    }

}