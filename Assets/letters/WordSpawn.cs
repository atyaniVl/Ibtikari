using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WordSpawn : MonoBehaviour
{
    [SerializeField] List<Letter> letters;
    [SerializeField] List<Transform> spawnPositions;
    void Start()
    {
        StartSpawn();
    }
    public void StartSpawn()
    {
        foreach(Letter letter in letters)
        {
            int posIndex = Random.Range(0, spawnPositions.Count-1);
            GameObject clone =
                Instantiate(letter.letter3D, spawnPositions[posIndex].position, Quaternion.identity);
            clone.tag = letter.letter.ToString();
            spawnPositions.RemoveAt(posIndex);
        }
    }
}
