using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CannonController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float moveSpeed = 8f;
    public float maxX = 7f;
    public float bulletSpeed = 24f;

    private void Update()
    {
        if (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver)
            return;

        HandleMovement();
        HandleShooting();
    }

    private void HandleMovement()
    {
        var kb = Keyboard.current;
        if (kb == null)
            return;

        float dir = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) dir -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) dir += 1f;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + dir * moveSpeed * Time.deltaTime, -maxX, maxX);
        transform.position = pos;
    }

    private void HandleShooting()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return;

        if (EventSystem.current.IsPointerOverGameObject())
            return;

        Vector3 spawnPos = firePoint.position;
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        if (bullet.TryGetComponent<Rigidbody>(out var rb))
            rb.linearVelocity = transform.forward * bulletSpeed;

        AudioManager.Instance.PlayShoot();
    }
}
