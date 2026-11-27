using UnityEngine;

// 일정 시간마다 지정한 범위 안의 랜덤 위치(지면 위)에 아이템을 생성한다.
// - 이 오브젝트의 위치가 생성 범위의 중심이 된다.
// - 같은 프리팹을 배열에 여러 번 넣으면 그만큼 자주 나온다 (가중치 대용).
public class ItemSpawner : MonoBehaviour
{
    [Header("생성할 아이템 프리팹 (코인, 보석)")] [SerializeField] private GameObject[] _itemPrefabs;

    [Header("생성 간격(초)")] [SerializeField] private float _spawnInterval = 3f;

    [Header("생성 범위 (X, Z 크기)")] [SerializeField] private Vector2 _areaSize = new(20f, 20f);

    [Header("지면 감지용 레이어")] [SerializeField] private LayerMask _groundMask = ~0;

    [Header("지면에서 띄울 높이 (피봇 보정)")] [SerializeField] private float _heightOffset = 0.5f;

    private float _timer;

    private void Update()
    {
        // 게임이 끝났으면 생성하지 않음
        if (GameManager._Inst != null && !GameManager._Inst._IsPlaying) return;

        _timer += Time.deltaTime;

        if (_timer >= _spawnInterval)
        {
            _timer -= _spawnInterval;
            Spawn_Item();
        }
    }

    private void Spawn_Item()
    {
        if (_itemPrefabs == null || _itemPrefabs.Length == 0) return;

        // 범위 안의 랜덤 X, Z 선택
        var randomPos = transform.position + new Vector3(
            Random.Range(-_areaSize.x * 0.5f, _areaSize.x * 0.5f),
            0f,
            Random.Range(-_areaSize.y * 0.5f, _areaSize.y * 0.5f));

        // 위에서 아래로 쏴서 지면 높이를 찾는다
        var rayStart = randomPos + Vector3.up * 50f;

        if (!Physics.Raycast(rayStart, Vector3.down, out var hit, 100f, _groundMask,
                QueryTriggerInteraction.Ignore))
        {
            Debug.LogWarning("ItemSpawner : 지면을 찾지 못해 생성을 건너뜀");
            return;
        }

        var prefab = _itemPrefabs[Random.Range(0, _itemPrefabs.Length)];
        var spawnPos = hit.point + Vector3.up * _heightOffset;

        Instantiate(prefab, spawnPos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
    }

    // 씬에서 이 오브젝트를 선택하면 생성 범위를 보여줌
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.4f);
        Gizmos.DrawWireCube(transform.position, new Vector3(_areaSize.x, 0.1f, _areaSize.y));
    }
}
