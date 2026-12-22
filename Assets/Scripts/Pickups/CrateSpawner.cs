using System.Collections.Generic;
using UnityEngine;

public class CrateSpawner : MonoBehaviour
{
    [SerializeField] Crate cratePrefab;
    [SerializeField] int crateAmount = 3;
    [SerializeField] float halfMapSize = 100f;
    private float spaceFromWall = 3f;

    private List<Crate> crates = new List<Crate>();

    private float spawnMargin = 0.5f; // makes the crate spawn just outside of the camera view
    private float prefabZoneRadius = 1f;
    [SerializeField] private Camera mainCam;

    [SerializeField] float checkInterval = 10f;
    [SerializeField] float maxDistanceFromCamera = 30f;
    private float timer;

    private void Start()
    {
        for (int i = 0; i < crateAmount; i++)
        {
            Crate crate = Instantiate(cratePrefab, gameObject.transform);
            crates.Add(crate);
            crate.transform.position = GetCrateLocation();
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            timer = checkInterval;
            foreach (Crate crate in crates)
            {

                if (!crate.gameObject.activeInHierarchy || Vector2.Distance(mainCam.transform.position, crate.transform.position) > maxDistanceFromCamera)
                {
                    crate.transform.position = GetCrateLocation();
                    crate.gameObject.SetActive(true);
                }
            }
        }
    }

    private Vector3 GetCrateLocation()
    {
        // Visible area in world units
        float halfScreenHeight = mainCam.orthographicSize;
        float halfScreenWidth = halfScreenHeight * mainCam.aspect;

        // Distance from the screen center to its corner, so the circle is outside the screen in every direction
        float spawnRadius = new Vector2(halfScreenWidth, halfScreenHeight).magnitude;

        // The farthest a spawn point may be from the map center, in x and in y
        float maxDistance = halfMapSize - spaceFromWall;

        // Declared outside the loop, so the fallback below can still use the last try
        Vector3 location = Vector3.zero;

        for (int i = 0; i < 10; i++)
        {
            // Random direction with length 1 in the circle
            Vector3 spawnDirection = Random.insideUnitCircle.normalized;
            if (spawnDirection == Vector3.zero)
            {
                spawnDirection = Vector3.up;
            }

            location = mainCam.transform.position + spawnDirection * (spawnRadius + spawnMargin);
            location.z = 0;

            // Inside the map = x and y are each inside the walls (Abs checks both sides at once)
            if (Mathf.Abs(location.x) < maxDistance && Mathf.Abs(location.y) < maxDistance && Physics2D.OverlapCircle(location, prefabZoneRadius) == null)
            {
                return location;
            }
        }

        // Fallback: all tries were outside, so push the last point inside the walls
        location.x = Mathf.Clamp(location.x, -maxDistance, maxDistance);
        location.y = Mathf.Clamp(location.y, -maxDistance, maxDistance);
        return location;
    }




}
