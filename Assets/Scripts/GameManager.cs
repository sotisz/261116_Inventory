using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager _Inst { get; private set; }

    public enum EState { Playing, Win, Lose }

    public EState _State { get; private set; } = EState.Playing;
    public bool _IsPlaying => _State == EState.Playing;

    [Header("게임 설정")] [SerializeField] private float _gameTime = 60f;

    [Header("HUD")] [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private TextMeshProUGUI _timerText;

    [Header("결과 화면")] [SerializeField] private GameObject _resultPanel;
    [SerializeField] private TextMeshProUGUI _resultText;

    [Header("게임 종료 시 꺼줄 스크립트 (카메라, 인터랙터, 줍기 등)")]
    [SerializeField] private MonoBehaviour[] _disableOnEnd;

    private float _remainTime;

    private void Awake()
    {
        _Inst = this;

        // 씬 재시작 시 timeScale이 0으로 남아 있는 것을 방지
        Time.timeScale = 1f;

        _remainTime = _gameTime;
        _resultPanel.SetActive(false);
    }

    private void Start()
    {
        // PlayerHealth._Inst는 Awake에서 설정되므로 Start에서 구독하면 안전
        PlayerHealth._Inst.OnDead += OnPlayerDead;
        Update_HUD();
    }

    private void OnDestroy()
    {
        if (PlayerHealth._Inst != null)
            PlayerHealth._Inst.OnDead -= OnPlayerDead;
    }

    private void Update()
    {
        if (!_IsPlaying) return;

        _remainTime -= Time.deltaTime;

        if (_remainTime <= 0f)
        {
            _remainTime = 0f;
            End_Game(EState.Win);
        }

        Update_HUD();
    }

    private void Update_HUD()
    {
        _hpText.text = "HP : " + PlayerHealth._Inst._Health;
        _timerText.text = Mathf.CeilToInt(_remainTime) + "초";
    }

    private void OnPlayerDead()
    {
        End_Game(EState.Lose);
    }

    private void End_Game(EState result)
    {
        // 승리/패배가 같은 프레임에 겹쳐도 먼저 처리된 결과만 인정
        if (!_IsPlaying) return;

        _State = result;
        Update_HUD();

        _resultPanel.SetActive(true);
        _resultText.text = result == EState.Win ? "생존 성공!" : "게임 오버";

        foreach (var script in _disableOnEnd)
            if (script != null)
                script.enabled = false;

        // 결과 화면의 버튼을 누를 수 있도록 커서 해제
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    // 결과 화면의 다시 시작 버튼에 연결
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
