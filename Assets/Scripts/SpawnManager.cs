using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    void Start()
    {

        StartCoroutine(SpawnRoutine());
        //InvokeRepeating(nameof(RandomSpawn), 0, 5f);

        //StartCoroutine(Hello());
        //StartCoroutine(Goodbye());
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(5);
        while (true)
        {
            RandomSpawn();
            yield return new WaitForSeconds(3);
        }
    }

    void RandomSpawn()
    {
        var index = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[index];
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    IEnumerator Goodbye()
    {
        while (true)
        {
            //Debug.Log("bye" + Time.frameCount + "" + Time.time);
            yield return null;
            //StartCoroutine(Hello());
            //yield return Hello();
        }       
    }

    //IEnumerator Hello()
   // {
        //Debug.Log("Hello" + Time.frameCount);
        //yield return null;
    //}

}
