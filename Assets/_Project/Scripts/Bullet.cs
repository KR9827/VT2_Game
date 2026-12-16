using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifeTime = 5.0f;
    private Vector3 _velocity;          // 現在の速度ベクトル
    private float _elapsedTime;          // 発射からの経過時間
    private bool _isAlive;              // 弾の生存

/// <summary>
/// 弾が生成された時の初期化
/// </summary>
/// <param name="initialVelocity">初速</param>
    public void Initialize(Vector3 initialVelocity)
    {
        _velocity = initialVelocity;
        _elapsedTime = 0.0f;
        _isAlive = true;

        Destroy(gameObject, lifeTime);
    }
    
    void Update()
    {
        if (!_isAlive) return;

        float dt = Time.deltaTime;
        _elapsedTime = dt;

        /* 今後ここに外的要因を足していく */

        // 今のフレームの移動量と距離
        Vector3 displacement = _velocity * dt;
        float distance = displacement.magnitude;

        // 衝突した場合
        if (distance >0.0001f)
        {
            Vector3 direction = _velocity / distance;

            // 今のフレームの移動方向と距離で衝突判定
            if (Physics.Raycast(transform.position, transform.forward.normalized, out RaycastHit hit, distance))
            {
                float speed = _velocity.magnitude;
                float hitTime = speed > 0.0001f ? (_elapsedTime - dt) + (hit.distance / speed) : _elapsedTime;

                OnHit(hit, hitTime);
                return;
            }
        }

        // 衝突がなければ進む
        transform.position += displacement;
    }

    private void OnHit(RaycastHit hit, float flightTime)
    {
        Debug.Log($"着弾：{hit.collider.name} / 距離：{hit.distance:F2}m / 到達時間：{flightTime:F4}秒");
        _isAlive = false;
        Destroy(gameObject);
    }
}
