using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private GameObject spherePrefab;
    [SerializeField] private Transform sphereSpawnPoint;

    public void MoveLeft()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }

    public void MoveRight()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    public void ShootForward()
    {
        Instantiate(spherePrefab, sphereSpawnPoint.transform.position, sphereSpawnPoint.transform.rotation);
    }
}