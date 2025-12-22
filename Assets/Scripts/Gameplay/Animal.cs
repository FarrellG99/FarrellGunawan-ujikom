using System;
using System.Collections;
using UnityEngine;

public class Animal : MonoBehaviour
{
    public Action<GameObject> OnDestroy;

    [SerializeField] private float speed = 5f;
    [SerializeField] private int score = 1;

    private void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        OnDestroy?.Invoke(gameObject);
        Destroy(gameObject);
    }

    public int ScoreReduceAmount()
    {
        return score;
    }
}