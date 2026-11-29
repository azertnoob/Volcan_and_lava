using UnityEngine;
using UnityEngine.SceneManagement;

public class LavaRising : MonoBehaviour
{
    public Transform targetA;
    public Transform targetB;
    public float speed = 2f;
    public Transform player;
    private Transform currentTarget;
    private Collider lavaCollider;

    void Start()
    {
        currentTarget = targetB;
        lavaCollider = GetComponent<Collider>();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, currentTarget.position) < 0.01f)
        {
            currentTarget = (currentTarget == targetA) ? targetB : targetA;
        }
        if (player == null || lavaCollider == null)
            return;
        Bounds b = lavaCollider.bounds;
        Vector3 p = player.position;
        bool insideArea = p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z;
        bool belowSurface = p.y < b.max.y;
        if (insideArea && belowSurface)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}