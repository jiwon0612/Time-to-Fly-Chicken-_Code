using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class TitlteUI : MonoBehaviour
{
    public UnityEvent OnStartEvent;

    private VisualElement _root;

    private VisualElement _paner;

    private Button _startBtn;
    private Button _settingBtn;
    private Button _tutorialBtn;
    private Button _exitBtn;
    private Button _settingBackBtn;
    private Button _tutorialBackBtn;

    private Slider _volumeSlider;
    private Slider _sFXSlider;
    private Slider _musicSlider;

    [SerializeField] private CharChoiceUI charChoiceUIComp;
    [SerializeField] private AudioMixer mixer;

    private void Awake()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;

        _paner = _root.Q<VisualElement>("Paner");

        _startBtn = _root.Q<Button>("StartBtn");
        _settingBtn = _root.Q<Button>("SettingBtn");
        _tutorialBtn = _root.Q<Button>("TutorialBtn");
        _exitBtn = _root.Q<Button>("ExitBtn");

        _settingBackBtn = _root.Q<Button>("SettingBackBtn");
        _tutorialBackBtn = _root.Q<Button>("TutorialBackBtn");

        _volumeSlider = _root.Q<Slider>("Volume");
        _sFXSlider = _root.Q<Slider>("SFX");
        _musicSlider = _root.Q<Slider>("Music");
    }

    private void Start()
    {
        _startBtn.RegisterCallback<ClickEvent>(StartBtnCallback);
        _settingBtn.RegisterCallback<ClickEvent>(SettingBtnCallback);
        _tutorialBtn.RegisterCallback<ClickEvent>(TutorialBtn);
        _exitBtn.RegisterCallback<ClickEvent>((x) => Application.Quit());

        _settingBackBtn.RegisterCallback<ClickEvent>(BackBtnCallback);
        _tutorialBackBtn.RegisterCallback<ClickEvent>(BackBtnCallback);

        _volumeSlider.RegisterCallback<ChangeEvent<float>>(OnChangeVolumValue);
        _sFXSlider.RegisterCallback<ChangeEvent<float>>(OnChangeSFXValue);
        _musicSlider.RegisterCallback<ChangeEvent<float>>(OnChangeMusicValue);

        _volumeSlider.value = 1;
        mixer.SetFloat("Master", Mathf.Log10(1) * 20);
        _sFXSlider.value = 1;
        mixer.SetFloat("SFX", Mathf.Log10(1) * 20);
        _musicSlider.value = 1;
        mixer.SetFloat("BGM", Mathf.Log10(1) * 20);


        _paner.style.display = DisplayStyle.Flex;
        OnStartEvent?.Invoke();
    }

    private void OnChangeVolumValue(ChangeEvent<float> evt)
    {
        float value = Mathf.Log10(_volumeSlider.value) * 20;
        mixer.SetFloat("Master", value);
    }
    private void OnChangeSFXValue(ChangeEvent<float> evt)
    {
        float value = Mathf.Log10(_sFXSlider.value) * 20;
        mixer.SetFloat("SFX", value);
    }
    private void OnChangeMusicValue(ChangeEvent<float> evt)
    {
        float value = Mathf.Log10(_musicSlider.value) * 20;
        mixer.SetFloat("BGM", value);
    }

    private void StartBtnCallback(ClickEvent evt)
    {
        charChoiceUIComp.MoveAnima();
        _paner.AddToClassList("Paner-Down");
        _paner.RegisterCallback<TransitionEndEvent>((x) => _paner.style.display = DisplayStyle.None);

    }

    private void SettingBtnCallback(ClickEvent evt)
    {
        _paner.AddToClassList("Paner-Setting");
    }
    private void TutorialBtn(ClickEvent evt)
    {
        _paner.AddToClassList("Paner-Tutorial");
    }

    private void BackBtnCallback(ClickEvent evt)
    {
        if (_paner.ClassListContains("Paner-Setting"))
            _paner.RemoveFromClassList("Paner-Setting");

        else if (_paner.ClassListContains("Paner-Tutorial"))
            _paner.RemoveFromClassList("Paner-Tutorial");
    }

}
