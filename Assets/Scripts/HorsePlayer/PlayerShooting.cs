using UnityEngine;
using System.Collections;
using UnityEditor.Experimental.GraphView;
using Unity.VectorGraphics;
using System.Xml.Serialization;

public class PlayerShooting : MonoBehaviour
{

    public int gunDamage = 1;
    public float fireRate = 0.25f;
    public float weaponRange = 50f;
    public float hitForce = 100f;
    public Transform gunEnd;

    [SerializeField] private LineRenderer laserLine;
    [SerializeField] private Camera fpsCam;
    [SerializeField] private AudioSource gunAudio;

    [Header("Recoil")]
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private PlayerController playerController;

    private Vector2 currentRecoil;
    private Vector2 targetRecoil;
    private Quaternion baseRotation;

    private WaitForSeconds shotDuration = new WaitForSeconds(0.07f);
    private float nextFire;
    private Controls controls;
    private float zoom;

    private void Awake()
    {
        controls = new Controls();
        zoom = 60;
        baseRotation = cameraHolder.localRotation;
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    void Update()
    {
        Shoot();
        Aim();
    }

    private void Aim()
    {
        if(controls.Player.Aim.IsPressed())
        {
            zoom = zoom * 0.95f;
            zoom = Mathf.Clamp(zoom, 30, 60);
            fpsCam.fieldOfView = Mathf.Clamp(zoom, 30, 60);
        }
        else if (!controls.Player.Aim.IsPressed() && zoom != 60f)
        {
            zoom = zoom * 1.05f;
            zoom = Mathf.Clamp(zoom, 30, 60);
            fpsCam.fieldOfView = Mathf.Clamp(zoom, 30, 60);
        }
    }

    private void Shoot()
    {
        if (controls.Player.Attack.IsPressed() && Time.time > nextFire)
        {
            Debug.Log("caca");
            playerController.AddRecoil();
            nextFire = Time.time + fireRate;
            StartCoroutine(ShotEffect());

            Vector3 rayOrigin = fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.0f));
            RaycastHit hit;

            laserLine.SetPosition(0, gunEnd.position);

            if (Physics.Raycast(rayOrigin, fpsCam.transform.forward, out hit, weaponRange))
            {
                laserLine.SetPosition(1, hit.point);
                ShootableThing health = hit.collider.GetComponent<ShootableThing>();

                if (health != null)
                {
                    health.Damage(gunDamage);
                }

                if (hit.rigidbody != null)
                {
                    hit.rigidbody.AddForce(-hit.normal * hitForce);
                }
            }
            else
            {
                laserLine.SetPosition(1, rayOrigin + (fpsCam.transform.forward * weaponRange));
            }
        }
    }

    private IEnumerator ShotEffect()
    {
        gunAudio.Play();

        laserLine.enabled = true;
        yield return shotDuration;
        laserLine.enabled = false;
    }
}