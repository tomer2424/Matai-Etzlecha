using TMPro;
using UnityEngine;

// Brings the boss in when the 15 minutes are over, and shows a warning for a few seconds
public class BossSpawner : MonoBehaviour
{
    [SerializeField] private GameObject lasagnaBoss;
    [SerializeField] private TextMeshProUGUI warningText;
    [SerializeField] private GameObject bossBar;
    [SerializeField] private float warningDuration = 3f;
    [SerializeField] private float spawnDistance = 18f; //just outside the screen 
    [SerializeField] private float maxDistanceFromCenter = 97f; //keeps the boss inside the walls (map is +-100)
    private float timer = 0;

    private GameObject player;
    private string playerTag = "Player";

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag(playerTag);
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                warningText.gameObject.SetActive(false);
            }
        }
    }

    // Called by GameTimer.OnTimeUp (wired in the Inspector)
    public void BossArrives()
    {
        //a random direction with length 1, like in EnemySpawner
        Vector3 direction = Random.insideUnitCircle.normalized;
        if (direction == Vector3.zero)
        {
            direction = Vector3.right;
        }

        //a point outside the screen, pushed back inside the walls if needed
        Vector3 spawnPosition = player.transform.position + direction * spawnDistance;
        spawnPosition.x = Mathf.Clamp(spawnPosition.x, -maxDistanceFromCenter, maxDistanceFromCenter);
        spawnPosition.y = Mathf.Clamp(spawnPosition.y, -maxDistanceFromCenter, maxDistanceFromCenter);
        spawnPosition.z = 0;

        lasagnaBoss.transform.position = spawnPosition;
        bossBar.SetActive(true);
        lasagnaBoss.SetActive(true);

        timer = warningDuration;
        warningText.gameObject.SetActive(true);
    }
}