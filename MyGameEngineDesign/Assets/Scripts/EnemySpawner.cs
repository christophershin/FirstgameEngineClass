using UnityEngine;

public class EnemySpawner : MonoBehaviour, IEnemySpawner
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    GameObject basicEnemy;


    public BaseEnemy SpawnEnemy()
    {
        GameObject e = Instantiate(basicEnemy, transform);
        return e.GetComponent<BaseEnemy>();
    }
}
