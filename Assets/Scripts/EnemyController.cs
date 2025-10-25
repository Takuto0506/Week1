using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;

    void Update()
    {
        // ƒvƒŒƒCƒ„[‚ğ’Ç‚¢‚©‚¯‚é
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
        }
    }
}
