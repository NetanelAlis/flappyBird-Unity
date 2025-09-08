
using DefaultNamespace;
using UnityEngine;

public class PlayerController : Singleton<PlayerController>
{
    [SerializeField] private Bird m_Bird;
    [SerializeField] private float m_JumpForce = 5f;

    private bool m_BirdJump;

    void Update()
    {
        handleJump();
    }

    void FixedUpdate()
    {
        if (m_BirdJump)
        {
            // לאפס מהירות כדי "לנצח" נפילה חזקה
            m_Bird.RigidBody2D.linearVelocity = Vector2.zero;

            // דחף מיידי – בלי להכפיל ב-fixedDeltaTime
            m_Bird.RigidBody2D.AddForce(Vector2.up * m_JumpForce, ForceMode2D.Impulse);

            // לצרוך את הדגל
            m_BirdJump = false;
        }
    }

    void handleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space)) 
            m_BirdJump = true;
    }
}
