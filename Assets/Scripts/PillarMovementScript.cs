using UnityEngine;

public class PillarMovementScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10.0f;
    private int lifeTime = 5;

    public void Kill()
    {
        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(Kill), lifeTime, lifeTime);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position -= new Vector3(moveSpeed, 0, 0);
    }
}
