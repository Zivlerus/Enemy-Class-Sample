using UnityEngine;

public class EnemyZig : Enemy
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Move()
    {
        Vector3 tempPos = pos;
        tempPos.x = Mathf.Sin(Time.time * Mathf.PI * 2) * 10;
        pos = tempPos;
        base.Move();
    }
}
