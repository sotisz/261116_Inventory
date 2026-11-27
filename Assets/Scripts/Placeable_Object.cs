//==============================================================================
using UnityEngine;
//==============================================================================
//  플레이어가 바라보는 지점에 오브젝트를 미리 보고( Ghost )
//  실제 배치하는 시스템을 관리..
public class Placable_Object : MonoBehaviour
{
    //-----------------------------------
    [Header("Placement Settings")]
    [SerializeField] GameObject _placedPrefab;  //  필드에 실제로 배치될 프리팹..

    public float _maxPlaceDist = 5f;            //  배치 가능한 최대 거리..
    public LayerMask _groundMask;               //  배치 대상이 되는 레이어..

    [Header("Ghost Visuals")]
    public Material _validGhost_Mat;            //  배치 가능 상태일 때 고스트에 적용할 머터리얼..
    public Material _inValidGhost_Mat;          //  배치 불가능 상태일 때 고스트에 적용할 머터리얼..

    // 내부 동작용 변수
    GameObject _ghostObject;                    //  가이드용 모의( 고스트 ) 오브젝트..
    Renderer[] _ghostRenderers;                 //  고스트 오브젝트의 모든 렌더러 (머터리얼 교체용)..
    bool _canPlace = false;                     //  현재 위치에 배치 가능한지 여부..
    //-----------------------------------
    void Start()
    {
        // 가이드용 모의 오브젝트 생성..
        Create_GhostObject();

    }// void Start()
    //-----------------------------------
    void Update()
    {
        //  매 프레임마다 고스트 오브젝트의
        //  위치 및 배치 상태 갱신..
        Update_GhostPostionAndValidity();

        // 좌클릭시 배치 시도..
        if (Input.GetMouseButtonDown(0))
            Try_PlaceObject();

    }// void Update()
    //-----------------------------------
    //  배치 전 위치 및 형태를 보여줄
    //  고스트(Ghost) 오브젝트 생성..
    void Create_GhostObject()
    {
        //  자기 자신( 현재 오브젝트 )을 복제하여
        //  고스트 오브젝트로 활용..
        _ghostObject = Instantiate(gameObject);
        _ghostObject.name = "Ghost_" + gameObject.name;

        //  무한 루프 및 중복 로직 방지를 위해
        //  고스트에 붙은 Placable_Object 컴포넌트 즉시 제거..
        DestroyImmediate(_ghostObject.GetComponent<Placable_Object>());

        //  고스트의 모든 자식 렌더러를 참조하여
        //  기본 머터리얼( 배치 불가 상태 )로 초기화..
        _ghostRenderers = _ghostObject.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in _ghostRenderers)
            r.material = _inValidGhost_Mat;

    }// void Create_GhostObject()
    //-----------------------------------
    //  카메라 시선 방향을 기반으로 배치 가능한 레이어를 감지하고,
    //  고스트의 위치와 배치 가능 여부를 갱신..
    void Update_GhostPostionAndValidity()
    {
        Camera cam = Camera.main;

        //  카메라 정면 방향으로 전방 레이캐스트 발사..
        Ray forwardRay = new(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(forwardRay, out RaycastHit forwardHit, _maxPlaceDist))
        {
            //  전방 충돌 지점에서 위로 3m 이동한 위치에서
            //  아래로 수직 레이캐스트 발사 ( 배치가능한 레이어 오브젝트 감지용 )..
            Vector3 downRayStart = forwardHit.point + Vector3.up * 3f;

            if (Physics.Raycast(downRayStart, Vector3.down, out RaycastHit downHit, 10f, _groundMask))
            {
                //  지형에 맞닿은 지점으로 고스트 위치 이동 및 회전 설정..
                _ghostObject.transform.position = downHit.point;
                _ghostObject.transform.rotation = Quaternion.identity;

                //  해당 지점이 경사도/거리 조건 등을 만족하는지 검증
                _canPlace = Validate_Placement(downHit);

                //  고스트 머터리얼 갱신 및 함수 종료..
                Update_GhostMaterial(_canPlace);
                return;

            }// if (Physics.Raycast(downRayStart, Vector3.down, out RaycastHit downHit, 10f, _groundMask))

        }// if (Physics.Raycast(forwardRay, out RaycastHit forwardHit, _maxPlaceDist))

        //  배치 가능한 지형을 찾지 못했을 경우..
        //  -   공중에 고스트를 위치시키고 배치 불가 상태로 변경..
        _canPlace = false;
        Update_GhostMaterial(_canPlace);
        _ghostObject.transform.position = cam.transform.position + cam.transform.forward * (_maxPlaceDist * 0.5f);

    }// void Update_GhostPostionAndValidity()
    //-----------------------------------
    //  레이캐스트에 감지된 지형이 실제 배치가 가능한지 체크..
    bool Validate_Placement(RaycastHit groundHit)
    {
        //  배치 거리가 최대 배치 거리 내에 있는지 체크..
        if (groundHit.distance > _maxPlaceDist) return false;

        //  지형의 경사각이 40도를 초과하면 배치 불가..
        //  -   지형의 Normal 벡터와 Up 벡터의 각도 체크..
        if (Vector3.Angle(groundHit.normal, Vector3.up) > 40f) return false;

        return true;

    }// bool Validate_Placement(RaycastHit groundHit)
    //-----------------------------------
    //  고스트 오브젝트의 머터리얼 색상 갱신..
    void Update_GhostMaterial(bool canPlace)
    {
        foreach (Renderer r in _ghostRenderers)
            r.material = canPlace ? _validGhost_Mat : _inValidGhost_Mat;

    }// void Update_GhostMaterial(bool canPlace)
    //-----------------------------------
    //  실제 오브젝트를 월드에 생성하고 인벤토리 수량을 차감한 뒤 배치 모드를 종료합니다.
    void Try_PlaceObject()
    {
        // 배치 불가능 상태이면 실행하지 않음
        if (!_canPlace) return;

        // 지정된 위치에 실제 배치용 프리팹(_placedPrefab) 생성
        GameObject placed = Instantiate(_placedPrefab, _ghostObject.transform.position, _ghostObject.transform.rotation);

        // 생성 위치를 Y축으로 1 unit 들어올림 (피봇 위치 보정용)
        placed.transform.position += Vector3.up * 1f;

        // 인벤토리 싱글톤을 참조하여 장착된 아이템 1개 소비
        InventoryManager inventory = InventoryManager._inst;
        inventory.Consume_EquippedItem();

        // 사용이 끝난 고스트 오브젝트 및 자기 자신(배치 가이드) 파괴
        Destroy(_ghostObject);
        Destroy(gameObject);
    }

    //-----------------------------------
    private void OnDisable()
    {
        // 비활성화되거나 파괴될 때 고스트 오브젝트 제거..
        if (_ghostObject != null)
            Destroy(_ghostObject);
    }
    //-----------------------------------
}
//==============================================================================