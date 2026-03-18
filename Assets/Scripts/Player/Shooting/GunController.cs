using UnityEngine;
using TMPro;
using System.Collections;
using TopDown.Audio;

namespace TopDown.Shooting
{
    public class GunController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firepoint;
        [SerializeField] private Animator muzzleFlashAnimator;
        private SoundManager soundManager;

        [Header("Ammo & Reload")]
        [SerializeField] private int maxAmmo = 10;
        [SerializeField] private float reloadTime = 1.5f;
        [SerializeField] private TextMeshProUGUI ammoText;

        private int currentAmmo;
        private bool isReloading = false;

        [Header("Cooldown")]
        [SerializeField] private float cooldown = 0.25f;
        private float cooldownTimer;

        [Header("SFX")]
        [SerializeField] private AudioClip shotSound;
        [SerializeField] private AudioClip reloadSound;
        [SerializeField] private AudioClip emptyClipSound;

        [Header("Out of Ammo UI")]
        [SerializeField] private GameObject outOfAmmoText;
        [SerializeField] private float outOfAmmoDisplayTime = 2f;
        private Coroutine outOfAmmoCoroutine;

        private void Awake()
        {
            if (soundManager == null)
            {
                GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
                if (audioObj != null)
                {
                    soundManager = audioObj.GetComponent<SoundManager>();
                }
            }
        }

        private void Start()
        {
            currentAmmo = maxAmmo;
            UpdateAmmoUI();
        }

        private void Update()
        {
            if (cooldownTimer > 0) cooldownTimer -= Time.unscaledDeltaTime;

            if (Input.GetKeyDown(KeyCode.R) && !isReloading && currentAmmo < maxAmmo)
            {
                StartCoroutine(Reload());
            }
        }

        private void Shoot()
        {
            if (isReloading || currentAmmo <= 0 || cooldownTimer > 0) return;

            muzzleFlashAnimator.SetTrigger("shoot");

            GameObject bullet = Instantiate(bulletPrefab, firepoint.position, firepoint.rotation, null);
            bullet.GetComponent<Projectile>().ShootBullet(firepoint);

            currentAmmo--;
            cooldownTimer = cooldown;
            UpdateAmmoUI();

            soundManager?.PlaySfx(shotSound);
        }

        private IEnumerator Reload()
        {
            isReloading = true;

            if (reloadSound != null) soundManager?.PlaySfx(reloadSound);

            ammoText.text = "Reloading...";

            yield return new WaitForSeconds(reloadTime);

            currentAmmo = maxAmmo;
            isReloading = false;
            UpdateAmmoUI();
        }

        private void UpdateAmmoUI()
        {
            if (ammoText != null)
            {
                ammoText.text = "Ammo: " + currentAmmo + " / " + maxAmmo;
            }
        }

        private void ShowOutOfAmmoText()
        {
            if (outOfAmmoText == null) return;

            if (outOfAmmoCoroutine != null)
            {
                StopCoroutine(outOfAmmoCoroutine);
            }

            outOfAmmoCoroutine = StartCoroutine(OutOfAmmoRoutine());
        }

        private IEnumerator OutOfAmmoRoutine()
        {
            outOfAmmoText.SetActive(true);
            yield return new WaitForSeconds(outOfAmmoDisplayTime);
            outOfAmmoText.SetActive(false);
        }

        private void OnShoot()
        {
            if (PauseMenu.isPaused) return;

            if (currentAmmo <= 0 && !isReloading)
            {
                soundManager?.PlaySfx(emptyClipSound);
                ShowOutOfAmmoText();
                return;
            }

            Shoot();
        }
    }
}
