using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class AnimalSpawner : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private GameObject animalPrefab;

    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private List<GameObject> listAnimals;

    private float _interval;

    private void Start()
    {
        _interval = spawnInterval;
    }

    private void Update()
    {
        if (Time.time > _interval)
        {
            Debug.Log(Time.time);
            _interval += spawnInterval;
            Debug.Log("Spawn Interval: " + spawnInterval);
            InstantiateAnimal(animalPrefab);
        }
    }


    private void InstantiateAnimal(GameObject animal)
    {
        if (listAnimals.Count < 3)
        {
            int index = Random.Range(0, spawnPoints.Count);
            animal.transform.position = spawnPoints[index].transform.position;
            animal.transform.rotation = spawnPoints[index].transform.rotation;
            var test =  Instantiate(animal, animal.transform.position, animal.transform.rotation);
            var animaltest = test.gameObject.GetComponent<Animal>();
            animaltest.OnDestroy += RemoveAnimal;
            animal.SetActive(true);
            listAnimals.Add(test);
        }
    }

    private void RemoveAnimal(GameObject animal)
    {
        foreach (var a in listAnimals.ToList())
        {
            if (animal.Equals(a))
            {
                gameManager.ReduceScore(animal.gameObject.GetComponent<Animal>().ScoreReduceAmount());
                a.SetActive(false);
                listAnimals.Remove(a);
                a.GetComponent<Animal>().OnDestroy -= RemoveAnimal;
            }
        }
    }
}