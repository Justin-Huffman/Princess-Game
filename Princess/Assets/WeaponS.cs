using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class WeaponS : MonoBehaviour
{
    [SerializeField] private float Range = 70.0f;
    [SerializeField] private LayerMask LayerMask;

    [SerializeField] private bool IsSemiAutomatic = false;

    [SerializeField] private float ShootDelay = 1.6f;

    [SerializeField] private GameObject shotgun;
    private float nextShootTime;

    private Camera mainCamera;
    private InputAction inputAction;

    private InputAction inspectAction;

    [SerializeField] private AudioClip ShootSound;
    private AudioSource audioSource;

    [SerializeField] private ParticleSystem MuzzleFlash;

    [SerializeField] private GameObject ImpactEffect;

    private Animator shotgunAnimator;

    private void Start()
    {
        mainCamera = GetComponentInParent<Camera>();
        inputAction = InputSystem.actions.FindAction("Attack");
        inspectAction = InputSystem.actions.FindAction("Inspect Held");

        audioSource = GetComponent<AudioSource>();
        shotgunAnimator = shotgun.GetComponent<Animator>();

        inputAction.started += OnAttackButtonPressed;
        inspectAction.started += OnInspectButtonPressed;
    }

    private void Update()
    {
        if (!IsSemiAutomatic && inputAction.IsPressed())
            Shoot();

        if (inspectAction.IsPressed())
            InspectWeapon();
    }


    private void OnAttackButtonPressed(InputAction.CallbackContext _)
    {
        if (IsSemiAutomatic)
            Shoot();
    }

    private void OnInspectButtonPressed(InputAction.CallbackContext _)
    {
        InspectWeapon();
    }

    private void OnDestroy()
    {
        inputAction.started -= OnAttackButtonPressed;
        inspectAction.started -= OnInspectButtonPressed;
    }

    private void InspectWeapon()
    {
        Animator shotgunAnimator = shotgun.GetComponent<Animator>();
        shotgunAnimator.Play("ShotgunInspect", 0, 0f);
    }

    private void Shoot()
    {
        if (Time.time < nextShootTime)
            return;

            audioSource.pitch = Random.Range(0.67f, 1.05f);
            audioSource.PlayOneShot(ShootSound);
            MuzzleFlash.Play();
            Animator shotgunAnimator = shotgun.GetComponent<Animator>();
            shotgunAnimator.Play("ShotgunFire", 0, 0f);


        nextShootTime = Time.time + ShootDelay;

        RaycastHit hit;
        if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, Range, LayerMask))
        {
            GameObject impact = Instantiate(ImpactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(impact, 1.0f);

            if (hit.collider.TryGetComponent(out TargetPH target))
            {
                Debug.Log($"Hit target {target.name}");
                target.TakeDamage(100);
            }
        }
    }
}
