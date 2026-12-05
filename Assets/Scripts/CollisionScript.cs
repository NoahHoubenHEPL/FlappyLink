using UnityEngine;
using System.Collections;

public class CollisionScript : MonoBehaviour
{
    [SerializeField] private MovementController flyingScript;
    [SerializeField] private GameManagerScript manager;

    // Update is called once per frame
    private void OnCollisionEnter2D(Collision2D collisionInfo)
    {
        if (collisionInfo.collider.tag == "Pillar")
        {
            Debug.Log("bonk!");
            flyingScript.enabled = false;
            manager.EndGame();
        }
    }

}
