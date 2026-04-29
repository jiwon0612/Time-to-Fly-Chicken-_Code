using UnityEngine;
using DG.Tweening;

public class CharChoiceUI : MonoBehaviour
{
    [SerializeField] private CharacterDataListSO charListData;
    [SerializeField] private GameObject charInfoPrefab;

    private RectTransform _content;
    public RectTransform _charChoiceUI;

    private void Awake()
    {
        _content = transform.Find("Content").GetComponent<RectTransform>();
        _charChoiceUI = transform.GetComponent<RectTransform>();
        foreach (CharacterDataSO item in charListData.characterList)
        {
            GameObject infoBox = Instantiate(charInfoPrefab, _content);
            infoBox.GetComponent<CharInfoUI>().Initialize(item, _charChoiceUI);
            _content.sizeDelta = new Vector2(_content.sizeDelta.x + 815, _content.sizeDelta.y);
        }
        _charChoiceUI.anchoredPosition = new Vector3(0, 900);
        _content.sizeDelta = new Vector2(_content.sizeDelta.x - 815, _content.sizeDelta.y);
        gameObject.SetActive(false);
    }

    public void MoveAnima()
    {
        gameObject.SetActive(true);
        _charChoiceUI.DOAnchorPosY(0, 1f).SetEase(Ease.OutSine);
    }
}
