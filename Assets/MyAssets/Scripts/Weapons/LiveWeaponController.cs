using UnityEngine;
using System.Collections;

public class LiveWeaponController : MonoBehaviour
{
    // --- Blueprint References (Set on initialization) ---
    private WeaponMountDataSO mountData;
    private WeaponCoreSO coreData;
    private SpaceshipController owner;

    // --- Runtime State ---
    private float currentWeaponHeat;
    private int currentMagazine;
    private bool isOverheated;
    private float reloadTimer;
    private float fireCooldown;
    private float chargeLevel; // For charge weapons
    private int burstShotsFired; // For burst weapons
    private GameObject turretHead;

    // --- Visuals & Audio ---
    private SpriteRenderer weaponSpriteRenderer;
    private AudioSource audioSource;

    private void Awake()
    {
        // Get references to components on this weapon's prefab
        weaponSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        turretHead = weaponSpriteRenderer.gameObject;
        audioSource = GetComponent<AudioSource>();
    }

    // This is called by the owner's input handler
    public void Fire(bool isFireButtonHeld)
    {
        // Universal checks: Can we fire at all?
        if (isOverheated || reloadTimer > 0) return;

        // Check against the owner's reactor state. We can use the CanPerformActions check you already have!
        if (owner.ReactorController != null && !owner.ReactorController.CanPerformActions)
        {
            return;
        }

        // Handle firing based on the weapon's defined mode
        switch (coreData.firingMode)
        {
            case WeaponCoreSO.FiringMode.SemiAuto:
                if (isFireButtonHeld) // Note: your input script handles single shots, this is a fallback
                {
                    AttemptSingleShot();
                }
                break;

            case WeaponCoreSO.FiringMode.FullAuto:
                if (isFireButtonHeld)
                {
                    AttemptSingleShot();
                }
                break;

            case WeaponCoreSO.FiringMode.Burst:
                if (isFireButtonHeld && fireCooldown <= 0 && burstShotsFired == 0)
                {
                    StartCoroutine(HandleBurstFire());
                }
                break;

            case WeaponCoreSO.FiringMode.Charge:
                if (isFireButtonHeld)
                {
                    chargeLevel += Time.deltaTime;
                    // Play charging sound/visuals here
                    if (chargeLevel >= coreData.chargeTime && fireCooldown <= 0)
                    {
                        AttemptSingleShot(coreData.fullChargeDamageMultiplier);
                        chargeLevel = 0f; // Reset charge after firing
                    }
                }
                else if (chargeLevel > 0)
                {
                    chargeLevel = 0f; // Reset if button is released
                }
                break;
        }
    }

    private void AttemptSingleShot(float damageMultiplier = 1.0f)
    {
        if (fireCooldown > 0) return;

        // Check ammo
        if (coreData.magazineSize > 0)
        {
            if (currentMagazine <= 0)
            {
                StartReload();
                return;
            }
            currentMagazine--;
        }

        // --- Execute the Shot ---
        // 1. Tell the owner's reactor to generate heat. This is server-authoritative.
        // Your input script seems to handle this, but the weapon should know its own heat cost.
        // We will assume the owner's input script will read `coreData.reactorHeatPerShot`.

        // 2. Add heat to the weapon itself (client-side state)
        if (coreData.maxWeaponHeat > 0)
        {
            currentWeaponHeat += coreData.weaponHeatPerShot;
            if (currentWeaponHeat >= coreData.maxWeaponHeat)
            {
                StartOverheat();
            }
        }

        // 3. Spawn projectile/raycast and play effects
        ExecuteFireEffect(damageMultiplier);

        // 4. Set the fire rate cooldown
        fireCooldown = 1f / coreData.fireRate;
    }

    private void ExecuteFireEffect(float damageMultiplier)
    {
        // This part would need to be an RPC call to the server in a real multiplayer game
        // to ensure the projectile spawns authoritatively.
        Debug.Log($"FIRING {coreData.weaponName} with damage multiplier {damageMultiplier}!");

        // Play sounds and visuals
        if (coreData.fireSound != null) audioSource.PlayOneShot(coreData.fireSound);
        if (coreData.muzzleFlashEffect != null) Instantiate(coreData.muzzleFlashEffect, transform.position, transform.rotation);

        // TODO: Projectile spawning logic here
        // if (coreData.isHitscan) { /* Raycast logic */ }
        // else { /* Instantiate coreData.ammoType projectile */ }
    }

    private IEnumerator HandleBurstFire()
    {
        fireCooldown = coreData.delayBetweenBursts; // Cooldown for the whole burst sequence
        while (burstShotsFired < coreData.burstShotCount)
        {
            AttemptSingleShot();
            burstShotsFired++;
            yield return new WaitForSeconds(1f / coreData.fireRate); // Delay between shots within the burst
        }
        burstShotsFired = 0; // Reset for the next burst
    }

    void Update()
    {
        // Handle all timers and state recovery
        if (fireCooldown > 0)
        {
            fireCooldown -= Time.deltaTime;
        }

        if (reloadTimer > 0)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0)
            {
                currentMagazine = coreData.magazineSize;
            }
        }

        if (isOverheated)
        {
            // The weapon is disabled during the overheat cooldown
            fireCooldown = coreData.overheatCooldownDuration;
            isOverheated = false;
        }

        // Weapon cooling
        if (currentWeaponHeat > 0)
        {
            currentWeaponHeat -= coreData.weaponCoolingRate * Time.deltaTime;
            currentWeaponHeat = Mathf.Max(0, currentWeaponHeat);
        }
    }

    private void StartReload()
    {
        if (reloadTimer <= 0)
        {
            reloadTimer = coreData.reloadTime;
        }
    }

    private void StartOverheat()
    {
        isOverheated = true;
        currentWeaponHeat = 0f;
        if (coreData.overheatSound != null) audioSource.PlayOneShot(coreData.overheatSound);
    }
}