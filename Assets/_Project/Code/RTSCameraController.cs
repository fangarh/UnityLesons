using UnityEngine;

public class RTSCameraController : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 25f;
    public float fastMoveMultiplier = 2f;

    [Header("Zoom")]
    public float zoomSpeed = 600f;
    public float minHeight = 10f;
    public float maxHeight = 70f;

    [Header("Rotate")]
    public float rotateSpeed = 120f; // degrees/sec
    public KeyCode rotateLeft = KeyCode.Q;
    public KeyCode rotateRight = KeyCode.E;

    [Header("Edge Scroll")]
    public bool edgeScrollEnabled = true;
    public int edgeSizePixels = 10;

    [Header("Bounds (world)")]
    public bool clampToBounds = true;
    public Vector2 worldMin = new Vector2(-95f, -95f);
    public Vector2 worldMax = new Vector2(95f, 95f);

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleMove();
        HandleZoom();
        HandleRotate();
        ClampPosition();
    }

    void HandleMove()
    {
        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            speed *= fastMoveMultiplier;

        Vector3 move = Vector3.zero;

        // WASD / Arrows
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move += Vector3.forward;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move += Vector3.back;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move += Vector3.left;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move += Vector3.right;

        // Edge scroll
        if (edgeScrollEnabled)
        {
            Vector3 mouse = Input.mousePosition;

            if (mouse.x <= edgeSizePixels) move += Vector3.left;
            if (mouse.x >= Screen.width - edgeSizePixels) move += Vector3.right;
            if (mouse.y <= edgeSizePixels) move += Vector3.back;
            if (mouse.y >= Screen.height - edgeSizePixels) move += Vector3.forward;
        }

        // Move relative to camera yaw only
        if (move.sqrMagnitude > 0.0001f)
        {
            Vector3 yawForward = transform.forward; yawForward.y = 0f; yawForward.Normalize();
            Vector3 yawRight = transform.right; yawRight.y = 0f; yawRight.Normalize();

            Vector3 worldMove = (yawForward * move.z + yawRight * move.x).normalized;
            transform.position += worldMove * speed * Time.deltaTime;
        }
    }


    void HandleZoom()
    {
        // Mouse wheel: positive = forward (zoom in), negative = backward (zoom out)
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            Vector3 pos = transform.position;
            pos.y -= scroll * (zoomSpeed * Time.deltaTime);
            pos.y = Mathf.Clamp(pos.y, minHeight, maxHeight);
            transform.position = pos;
        }
    }

    void HandleRotate()
    {
        float dir = 0f;
        if (Input.GetKey(rotateLeft)) dir -= 1f;
        if (Input.GetKey(rotateRight)) dir += 1f;

        if (Mathf.Abs(dir) > 0.0001f)
        {
            transform.Rotate(Vector3.up, dir * rotateSpeed * Time.deltaTime, Space.World);
        }
    }

    void ClampPosition()
    {
        if (!clampToBounds) return;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, worldMin.x, worldMax.x);
        pos.z = Mathf.Clamp(pos.z, worldMin.y, worldMax.y);
        transform.position = pos;
    }
}
