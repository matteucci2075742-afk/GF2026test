
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private int maxAmmo = 10;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private float laserRange = 50f;

    [SerializeField] private Animator animator;
    [SerializeField] private string aimLayerName = "UpperBody";

    private int currentAmmo;
    private float nextFireTime;
    private bool isReloading;

    private LineRenderer laser;

    private void Awake()
    {
        currentAmmo = maxAmmo;

        laser = gameObject.AddComponent<LineRenderer>();
        laser.positionCount = 2;
        laser.startWidth = 0.04f;
        laser.endWidth = 0.01f;
        laser.useWorldSpace = true;
        laser.enabled = false;

        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Unlit")
        );

        laser.material = material;
        laser.startColor = Color.red;
        laser.endColor = Color.red;

        if (animator != null)
        {
            int aimLayer = animator.GetLayerIndex(aimLayerName);

            if (aimLayer != -1)
            {
                animator.SetLayerWeight(aimLayer, 0f);
            }
        }
    }

    private void Update()
    {
        // AIMING
        if (animator != null && Mouse.current != null)
        {
            bool isAiming = Mouse.current.rightButton.isPressed;

            int aimLayer = animator.GetLayerIndex(aimLayerName);

            if (aimLayer != -1)
            {
                animator.SetLayerWeight(
                    aimLayer,
                    isAiming ? 1f : 0f
                );
            }
        }

        if (isReloading)
            return;

        // SHOOTING
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }

        // RELOAD
        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            StartCoroutine(Reload());
        }
    }

    private void Shoot()
    {
        if (currentAmmo <= 0)
            return;

        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + fireRate;
        currentAmmo--;

        Vector3 startPosition = firePoint.position;

        Vector3 endPosition = startPosition +
                              firePoint.forward * laserRange;

        if (Physics.Raycast(
            startPosition,
            firePoint.forward,
            out RaycastHit hit,
            laserRange))
        {
            endPosition = hit.point;
        }

        laser.SetPosition(0, startPosition);
        laser.SetPosition(1, endPosition);
        laser.enabled = true;

        StartCoroutine(HideLaser());
    }

    private IEnumerator HideLaser()
    {
        yield return new WaitForSeconds(0.08f);

        laser.enabled = false;
    }

    private IEnumerator Reload()
    {
        if (currentAmmo == maxAmmo)
            yield break;

        isReloading = true;

        yield return new WaitForSeconds(1.5f);

        currentAmmo = maxAmmo;

        isReloading = false;
    }
}
