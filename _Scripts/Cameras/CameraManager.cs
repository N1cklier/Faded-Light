using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    public float followSpeed = 2f;
    public Camera startCamera;

    private Camera currentActiveCamera;
    private Camera targetCamera;
    private bool isTransitioning = false;
    private float transitionProgress = 0f;
    private float transitionSpeed = 3f;

    private Transform playerTransform;
    private bool isFollowingPlayer = false;
    private float leftBoundary;
    private float rightBoundary;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;

        Camera[] allCameras = FindObjectsOfType<Camera>();
        foreach (Camera cam in allCameras)
        {
            cam.gameObject.SetActive(false);
        }

        if (startCamera != null)
        {
            currentActiveCamera = startCamera;
            currentActiveCamera.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (isTransitioning && targetCamera != null)
        {
            transitionProgress += Time.deltaTime * transitionSpeed;
            if (transitionProgress >= 1f)
                CompleteTransition();
        }

        if (isFollowingPlayer && playerTransform != null && currentActiveCamera != null)
        {
            Vector3 currentPos = currentActiveCamera.transform.position;
            float targetX = Mathf.Clamp(playerTransform.position.x, leftBoundary, rightBoundary);
            float newX = Mathf.Lerp(currentPos.x, targetX, followSpeed * Time.deltaTime);

            currentActiveCamera.transform.position = new Vector3(
                newX,
                currentPos.y,
                currentPos.z
            );
        }
    }

    public void StartFollowingPlayer(float leftBound, float rightBound)
    {
        isFollowingPlayer = true;
        leftBoundary = leftBound;
        rightBoundary = rightBound;

        if (playerTransform != null && currentActiveCamera != null)
        {
            float startX = Mathf.Clamp(playerTransform.position.x, leftBoundary, rightBoundary);
            currentActiveCamera.transform.position = new Vector3(
                startX,
                currentActiveCamera.transform.position.y,
                currentActiveCamera.transform.position.z
            );
        }
    }

    public void StopFollowingPlayer()
    {
        isFollowingPlayer = false;
    }

    public void SwitchToCamera(Camera targetCam)
    {
        if (targetCam == null || targetCam == currentActiveCamera)
            return;

        StopFollowingPlayer();
        targetCamera = targetCam;
        isTransitioning = true;
        transitionProgress = 0f;
    }

    private void CompleteTransition()
    {
        if (currentActiveCamera != null)
            currentActiveCamera.gameObject.SetActive(false);

        targetCamera.gameObject.SetActive(true);
        currentActiveCamera = targetCamera;

        isTransitioning = false;
        targetCamera = null;
    }

    public void SetCameraInstant(Camera targetCam)
    {
        if (targetCam == null || targetCam == currentActiveCamera)
            return;

        StopFollowingPlayer();

        Camera[] allCameras = FindObjectsOfType<Camera>(true);
        foreach (Camera cam in allCameras)
        {
            cam.gameObject.SetActive(false);
        }

        targetCam.gameObject.SetActive(true);
        currentActiveCamera = targetCam;

        isTransitioning = false;
        targetCamera = null;
    }

    public void SetCameraInstant(Transform cameraTransform)
    {
        if (cameraTransform == null) return;
        Camera targetCam = cameraTransform.GetComponent<Camera>();
        if (targetCam != null) SetCameraInstant(targetCam);
    }

    public Camera GetCurrentCamera()
    {
        return currentActiveCamera;
    }

    public bool IsFollowingPlayer()
    {
        return isFollowingPlayer;
    }

    public void FindAndSetCameraByPlayerPosition()
    {
        Camera[] allCameras = FindObjectsOfType<Camera>(true);
        Camera closestCamera = null;
        float minDistance = Mathf.Infinity;

        Vector3 playerPos = GameObject.FindGameObjectWithTag("Player").transform.position;

        foreach (Camera cam in allCameras)
        {
            if (cam.name.Contains("Kitchen") && SaveManager.Instance != null && !SaveManager.Instance.IsKitchenEventDone())
                continue;
            float distance = Vector2.Distance(cam.transform.position, playerPos);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestCamera = cam;
            }
        }

        if (closestCamera != null)
        {
            SetCameraInstant(closestCamera);
        }
    }


}