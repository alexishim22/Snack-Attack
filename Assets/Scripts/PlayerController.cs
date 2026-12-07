using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float xBoundary = 7f;
    public float zBoundary = 4f;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        // Get input from WASD or Arrow Keys
        float moveX = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float moveZ = Input.GetAxis("Vertical");   // W/S or Up/Down

        Vector3 moveDir = new Vector3(moveX, 0f, moveZ).normalized;
        transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.World);

        // Clamp position within boundaries so the player stays on screen
        float clampedX = Mathf.Clamp(transform.position.x, -xBoundary, xBoundary);
        float clampedZ = Mathf.Clamp(transform.position.z, -zBoundary, zBoundary);

        transform.position = new Vector3(clampedX, transform.position.y, clampedZ);
    }
}