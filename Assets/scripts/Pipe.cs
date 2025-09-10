using DefaultNamespace;
using Unity.VisualScripting;
using UnityEngine;

public class Pipe : MonoBehaviour
{

    [SerializeField] private Rigidbody2D m_RigidBody2D;

    public Rigidbody2D RigidBody2D => m_RigidBody2D;
    private bool m_Active;
    [SerializeField] private float m_Speed = 2f;
    private readonly float endOfScreenX = 3.5f;

    public void makeActive(bool active, float speed)
    {
        this.m_Active = active;
        this.m_Speed = speed;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (this.m_Active)
        {
            var pos = transform.position;
            pos += Vector3.left * Time.deltaTime * this.m_Speed;
            transform.position = pos;


            if (pos.x < -endOfScreenX)
            {
                GameManager.Instance.RemovePipesFromScreen(this);
            }

        }
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (!System.Enum.TryParse<Tags>(collision.tag, out var tag))
        {
            Debug.LogWarning($"Unhandled/Unknown tag: {collision.tag}");
            return;
        }

        switch (tag)
        {
            case Tags.Spawn:
                GameManager.Instance.SpawnOne();
                break;

            case Tags.AddScore:
                GameManager.Instance.IncreaseScore();
                break;

            case Tags.Player:
                GameManager.Instance.GameOver();
                break;

            default:
                // אופציונלי: טיפול דיפולטי
                break;
        }
    }
}