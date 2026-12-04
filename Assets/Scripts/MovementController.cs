using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    [SerializeField] private float jumpHeight = 10.0f;
    [SerializeField] private Rigidbody2D rbPlayer;

    void ProcessSpace()
    {
        rbPlayer.linearVelocity = new Vector3(0, jumpHeight, 0);
    }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
    async Task Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ProcessSpace();
        }
    }

}
