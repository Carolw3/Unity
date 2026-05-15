using System;
using UnityEngine;

public class FMSFlyAi : MonoBehaviour
{
    enum FlyStates
    {
        Move,
        Attack
    }

    public Transform Player;

    private Rigidbody2D _rigidbody;
    public float speed = 3.0f;

    [SerializeField]
    Vector2 direction = new Vector2(1, 0.25f);

    [SerializeField] LayerMask Ground;
    public Transform UpPoint;
    public Transform LateralPoint;
    public Transform DownPoint;
    Collider2D upHit, lateralHit, downHit;

    float attackDistance = 10.0f;

    float _elapsedTime = 0f;
    public float _ratioShoot = 1.5f;

    // Prefab separado para la bala
    public Bullet bulletPrefab;

    public float radiusDetectWalls = 0.25f;

    FSM<FlyStates> brain;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        InitFSM();
    }

    void Update()
    {
        brain.Update();
    }

    public void InitFSM()
    {
        brain = new FSM<FlyStates>(FlyStates.Move);
        brain.SetOnEnter(FlyStates.Move, () => _elapsedTime = 0f);
        brain.SetOnEnter(FlyStates.Attack, () => {});
        brain.SetOnStay(FlyStates.Move, MoveUpdate);
        brain.SetOnStay(FlyStates.Attack, AttackUpdate);
    }

    public void AttackUpdate()
    {
        direction = Player.position - transform.position;
        direction.Normalize();
        _rigidbody.linearVelocity = direction * speed;

        _elapsedTime += Time.deltaTime;
        if (_elapsedTime > _ratioShoot)
        {
            _elapsedTime = 0f;
            Bullet currentBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            currentBullet.dir = direction;
        }
    }

    public void MoveUpdate()
    {
        _rigidbody.linearVelocity = direction * speed;

        if (DetectCollision())
        {
            ChangeDirection();
        }

        if (IsPlayerCloseByDistance())
        {
            brain.ChangeState(FlyStates.Attack);
        }
    }

    bool DetectCollision()
    {
        upHit      = Physics2D.OverlapCircle(UpPoint.position,      radiusDetectWalls, Ground);
        downHit    = Physics2D.OverlapCircle(DownPoint.position,     radiusDetectWalls, Ground);
        lateralHit = Physics2D.OverlapCircle(LateralPoint.position,  radiusDetectWalls, Ground);
        return upHit || downHit || lateralHit;
    }

    void ChangeDirection()
    {
        if (lateralHit)
        {
            transform.Rotate(0, 180, 0);
            direction.x = -direction.x;
        }
        if (upHit && direction.y > 0)
        {
            direction.y = -direction.y;
        }
        if (downHit && direction.y < 0)
        {
            direction.y = -direction.y;
        }
    }

    bool IsPlayerCloseByDistance()
    {
        return Vector2.Distance(transform.position, Player.position) <= attackDistance;
    }
}