using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Events;

public class GameOverUI : MonoBehaviour
{
    public UnityEvent OnGameOverEvent;
    public UnityEvent OnStartGameEvent;

    private VisualElement _root;

    private VisualElement _mainPanel;

    private Button _ressetBtn;
    private Button _exitBtn;

    private Label _score;

    [SerializeField] private ScoreManager score;
    private void Awake()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;

        _mainPanel = _root.Q<VisualElement>("MainPaner");

        _ressetBtn = _root.Q<Button>("ResetBtn");
        _exitBtn = _root.Q<Button>("ExitBtn");

        _score = _root.Q<Label>("Score");
    }

    private void Start()
    {
        _ressetBtn.RegisterCallback<ClickEvent>(RessetClickEvent);
        _exitBtn.RegisterCallback<ClickEvent>(ExitClickEvet);
        OnStartGameEvent?.Invoke();
    }

    private void SetScore()
    {
        StartCoroutine(ScoreCoroutine());   
    }

    private IEnumerator ScoreCoroutine()
    {
        for (int i = 0; i < 80; i++)
        {
            float num = Random.Range(0, 4000);
            _score.text = $"Score : {num}";
            yield return new WaitForSeconds(0.05f);
        }

        _score.text = $"Score : {score.Score}";
    }

    private void ExitClickEvet(ClickEvent evt)
    {
        Application.Quit();
        Debug.Log("나가기");
    }

    private void RessetClickEvent(ClickEvent evt)
    {
        SceneManager.LoadScene(0);
        Debug.Log("돌아가기");
    }

    public void SetGameOverUI()
    {
        _mainPanel.RemoveFromClassList("GameOver-Down");
        OnGameOverEvent?.Invoke();
        SetScore();
    }
}
