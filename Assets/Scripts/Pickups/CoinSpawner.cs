using UnityEngine;
using UnityEngine.Pool;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private CoinBehaviour coinPrefab;
    private ObjectPool<CoinBehaviour> coinPool;


    private void Awake()
    {
        coinPool = new ObjectPool<CoinBehaviour>(CreateNewCoin, OnCoinTaken, OnCoinReturned, DestroyCoin);
    }

    private CoinBehaviour CreateNewCoin()
    {
        CoinBehaviour coin = Instantiate(coinPrefab, gameObject.transform);
        coin.SetPool(coinPool);
        return coin;
    }
    private void OnCoinTaken(CoinBehaviour coin)
    {
        coin.gameObject.SetActive(true);
    }
    private void OnCoinReturned(CoinBehaviour coin)
    {
        coin.gameObject.SetActive(false);
    }
    private void DestroyCoin(CoinBehaviour coin)
    {
        if (coin != null)
        {
            Destroy(coin.gameObject);
        }
    }

    public void SpawnCoin(Vector2 spawnPosition, int xpAmount)
    {
        CoinBehaviour coin = coinPool.Get();
        coin.SetXPAmount(xpAmount);
        coin.transform.position = spawnPosition;
    }
}
