//==============================================================

using UnityEngine;
using System.Collections;

//==============================================================
//  FPS 스타일 카메라 컨트롤러..
//  -   Player 오브젝트에 컴포넌트 추가..
//  -   카메라는 자식 오브젝트로 추가..
//      -   _cameraTransform에 자식 Camera를 연결할 것..
//  -   카메라가 자체 회전으로 Yaw + Pitch를 처리..
//  -   플레이어 바디는 회전하지 않음..
//      -   이동 방향은 카메라 forward 기준..
//==============================================================
public class FPSCameraController : MonoBehaviour
{
    //--------------------------------
    [Header("카메라 설정")] [Tooltip("카메라 Transform (보통 Player의 자식 Camera 오브젝트)")]
    public Transform _cameraTransform;

    //--------------------------------
    [Header("마우스 감도")] public float _sensitivityX = 2f;

    public float _sensitivityY = 2f;

    //--------------------------------
    [Header("수직 회전 제한 (도)")] public float _minVerticalAngle = -80f;

    public float _maxVerticalAngle = 80f;

    //--------------------------------
    [Header("부드러움 (0 = 즉각 반응)")] [Range(0f, 0.95f)]
    public float _smoothing = 0f;

    //--------------------------------
    [Header("이동 설정")] public float _moveSpeed = 5f;

    //  이동 속도 배율 (아이템 효과용, 기본 1배)..
    private float _speedMultiplier = 1f;

    //  진행 중인 속도 증가 코루틴..
    private Coroutine _boostRoutine;

    //--------------------------------
    //  현재  pitch ( x축 ) 각도..
    private float _pitchAngle = 0f;

    //  현재  yaw ( y축 ) 각도..
    private float _yawAngle = 0f;

    //  목표  pitch ( x축 ) 각도..
    private float _targetPitch = 0f;

    //  목표  yaw ( y축 ) 각도..
    private float _targetYaw = 0f;

    //--------------------------------
    private IEnumerator Start()
    {
        // 카메라의 월드 회전에서 초기 Yaw/Pitch 추출
        if (_cameraTransform != null)
        {
            var euler = _cameraTransform.eulerAngles;
            _yawAngle = euler.y;
            _pitchAngle = euler.x > 180f ? euler.x - 360f : euler.x; // (-180, 180] 범위 정규화
            _targetYaw = _yawAngle;
            _targetPitch = _pitchAngle;
        } // if (_cameraTransform != null)

        /*
            커서 잠금이 실제로 적용될 때까지 1~2프레임 대기..
            -   잠금 직전 마우스 델타가 튀는 현상 방지..
        */
        yield return null;
        yield return null;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    } // IEnumerator Start()

    //--------------------------------
    private void Update()
    {
        //  마우스 커서 관리..
        HandleCursorToggle();

        //  카메라 회전 관리..
        HandleMouseLook();

        //  이동 관리..
        HandleMovement();
    } // void Update()

    //--------------------------------
    //  카메라 회전 관리..
    private void HandleMouseLook()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        //  입력 값 가져오기..
        var mouseX = Input.GetAxisRaw("Mouse X") * _sensitivityX;
        var mouseY = Input.GetAxisRaw("Mouse Y") * _sensitivityY;

        //  목표 회전값 설정..
        _targetYaw += mouseX;
        _targetPitch -= mouseY; // 회전값 특성상 y축 회전값이 증가하면
        // 아래를 바라보게 됨..
        // -   마우스 위 → 카메라 위..
        _targetPitch = Mathf.Clamp(_targetPitch, _minVerticalAngle, _maxVerticalAngle);

        //  _smoothing 값이 있으면 보간적용..
        if (_smoothing > 0f)
        {
            var t = 1f - Mathf.Pow(_smoothing, Time.deltaTime * 60f);
            _yawAngle = Mathf.Lerp(_yawAngle, _targetYaw, t);
            _pitchAngle = Mathf.Lerp(_pitchAngle, _targetPitch, t);
        }
        else
        {
            _yawAngle = _targetYaw;
            _pitchAngle = _targetPitch;
        }

        //  카메라 자체가 Yaw + Pitch를 모두 처리..
        //  -   플레이어 바디(transform)는 회전하지 않음
        if (_cameraTransform != null)
            _cameraTransform.localRotation = Quaternion.Euler(_pitchAngle, _yawAngle, 0f);
    } // void HandleMouseLook()

    //--------------------------------
    //  이동 관리..
    private void HandleMovement()
    {
        if (_cameraTransform == null) return;

        var h = Input.GetAxisRaw("Horizontal"); // A / D, 방향키 좌우..
        var v = Input.GetAxisRaw("Vertical"); // W / S, 방향키 상하..

        if (h == 0f && v == 0f) return;

        //  카메라의 forward / right를 수평면에 투영하여
        //  이동 방향 결정..
        var forward = _cameraTransform.forward;
        var right = _cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        var moveDir = (forward * v + right * h).normalized;
        transform.position += moveDir * (_moveSpeed * _speedMultiplier * Time.deltaTime);
    } // void HandleMovement()

    //--------------------------------
    //  일정 시간 동안 이동 속도를 배율만큼 증가..
    //  -   이미 증가 중이면 중첩하지 않고 지속 시간만 새로 갱신..
    public void Boost_Speed(float multiplier, float duration)
    {
        if (_boostRoutine != null)
            StopCoroutine(_boostRoutine);

        _boostRoutine = StartCoroutine(BoostRoutine(multiplier, duration));
    } // public void Boost_Speed(float multiplier, float duration)

    private IEnumerator BoostRoutine(float multiplier, float duration)
    {
        _speedMultiplier = multiplier;

        yield return new WaitForSeconds(duration);

        _speedMultiplier = 1f;
        _boostRoutine = null;
    } // private IEnumerator BoostRoutine(float multiplier, float duration)

    //---------------------------------------
    //  마우스 커서 관리..
    private void HandleCursorToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            var locked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = locked;
        }
    } // void HandleCursorToggle()
    //---------------------------------------
} // public class FPSCameraController : MonoBehaviour
//==============================================================