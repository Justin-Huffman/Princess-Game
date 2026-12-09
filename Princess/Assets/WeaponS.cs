using UnityEngine;
using UnityEngine.InputSystem;
public class WeaponS : MonoBehaviour
{
    [SerializeField] private float Range = 70.0f;
    [SerializeField] private LayerMask LayerMask;

    [SerializeField] private bool IsSemiAutomatic = false;

    [SerializeField] private float ShootDelay = 0.3f;
    private float nextShootTime;

    private Camera mainCamera;
    private InputAction inputAction;

    private void Start()
    {
        mainCamera = GetComponentInParent<Camera>();
        inputAction = InputSystem.actions.FindAction("Attack");

        inputAction.started += OnAttackButtonPressed;
    }

    private void Update()
    {
        if (!IsSemiAutomatic && inputAction.IsPressed())
            Shoot();
    }


    private void OnAttackButtonPressed(InputAction.CallbackContext _)
    {
        if (IsSemiAutomatic)
            Shoot();
    }

    private void OnDestroy()
    {
        inputAction.started -= OnAttackButtonPressed;
    }

    private void Shoot()
    {
        if (Time.time < nextShootTime)
            return;

        nextShootTime = Time.time + ShootDelay;

        RaycastHit hit;
        if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, Range, LayerMask))
        {
            if (hit.collider.TryGetComponent(out TargetPH target))
            {
                Debug.Log($"Hit target {target.name}");
                target.TakeDamage(100);
            }
        }
    }
}
