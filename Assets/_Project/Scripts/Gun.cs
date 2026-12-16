using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    // 弾のプレファブ
    [SerializeField] private GameObject bulletPrefab;
    // 弾の初速
    [SerializeField] private float muzzleVelocity = 792.0f;
    // 弾の発射位置
    [SerializeField] private Transform muzzlePoint;

    [SerializeField] private string fireActionName = "Fire";

    private PlayerInput _playerInput;
    private InputAction _fireAction;

    
    void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        if (_playerInput == null || _playerInput.actions == null) return;

        _fireAction = _playerInput.actions.FindAction(fireActionName, throwIfNotFound: false);
        if (_fireAction != null)
        {
            _fireAction.performed += OnFirePerformed;
        }
    }

    private void OnDisable() 
    {
        if (_fireAction != null)
        {
            _fireAction.performed -= OnFirePerformed;
        }
    }

    public void OnFirePerformed(InputAction.CallbackContext context)
    {
        if (bulletPrefab == null) return;

        // 弾の生成
        GameObject bulletObj = Instantiate(bulletPrefab, muzzlePoint.position, muzzlePoint.rotation);

        // 初速度ベクトルを弾に渡す
        Vector3 initialVelocity = muzzlePoint.forward.normalized * muzzleVelocity;
        if (bulletObj.TryGetComponent(out Bullet bullet))
        {
            bullet.Initialize(initialVelocity);
        }


        Debug.Log("左クリックを押した");
    }
}
