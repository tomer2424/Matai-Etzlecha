using UnityEngine;
using UnityEngine.Pool;

public class MeatballSpawner : MonoBehaviour
{
    [SerializeField] private MeatballBehaviour meatballPrefab;
    private ObjectPool<MeatballBehaviour> meatballPool;


    private void Awake()
    {
        meatballPool = new ObjectPool<MeatballBehaviour>(CreateNewMeatball, OnMeatballTaken, OnMeatballReturned, DestroyMeatball);
    }

    private MeatballBehaviour CreateNewMeatball()
    {
        MeatballBehaviour meatball = Instantiate(meatballPrefab, gameObject.transform);
        meatball.SetPool(meatballPool);
        return meatball;
    }
    private void OnMeatballTaken(MeatballBehaviour meatball)
    {
        meatball.gameObject.SetActive(true);
    }
    private void OnMeatballReturned(MeatballBehaviour meatball)
    {
        meatball.gameObject.SetActive(false);
    }
    private void DestroyMeatball(MeatballBehaviour meatball)
    {
        if (meatball != null)
        {
            Destroy(meatball.gameObject);
        }
    }

    public void SpawnMeatball(Vector2 spawnPosition, Vector2 direction, float damage)
    {
        MeatballBehaviour meatball = meatballPool.Get();
        meatball.Launch(direction, spawnPosition, damage);
    }
}
