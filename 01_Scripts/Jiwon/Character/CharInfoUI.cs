using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class CharInfoUI : MonoBehaviour
{
    private Image _charImage;
    private TextMeshProUGUI _nameText, _tultipText;
    private Button _choiceBtn;

    private RectTransform _owner;

    private void Awake()
    {
        _charImage = transform.Find("CharImageInfo").GetComponent<Image>();
        _nameText = transform.Find("NameText").GetComponent<TextMeshProUGUI>();
        _tultipText = transform.Find("TultipText").GetComponent<TextMeshProUGUI>();
        _choiceBtn = GetComponent<Button>();
    }

    public void Initialize(CharacterDataSO data, RectTransform owner)
    {
        _charImage.sprite = data.fourthSprite;
        _nameText.text = data.charName;
        _tultipText.text = data.charTultip;
        _choiceBtn.onClick.AddListener(() => {
            SkillManager.Instance.Initialize(data.skillType, data);
            _owner.DOAnchorPosY(900, 0.5f).SetEase(Ease.OutSine).
            OnComplete(() => SceneManager.LoadScene(1));
        });
        _owner = owner;
    }

}
