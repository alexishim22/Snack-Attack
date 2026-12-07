using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snack3D : MonoBehaviour
{
    public float fallSpeed = 5f;
    public int scoreValue = 10;
    public bool isHazard = false;
    public float destroyY = -2f;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        // Move downward on the Y axis
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // Destroy if it falls below the floor
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        if (other.CompareTag("Player"))
        {
            GameManager gm = GameManager.Instance != null
                ? GameManager.Instance
                : Object.FindFirstObjectByType<GameManager>();

            if (gm != null)
            {
                if (isHazard)
                {
                    gm.LoseLife();
                }
                else
                {
                    gm.AddScore(scoreValue);
                }
            }

            Destroy(gameObject);
        }
    }
}