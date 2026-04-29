using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;

public class CutSceneManager : MonoBehaviour
{
    public List<Sprite> sss = new List<Sprite>();

    public SkillType skillType;

    [SerializeField]
    private GameObject egg;
    [SerializeField]
    private GameObject prevEgg;
    [SerializeField]
    private GameObject legs;

    [SerializeField]
    private DeadLineTutorial dead;
    [SerializeField]
    private Tutorial_Tilt tilt;
    [SerializeField]
    private RotationLegsTutorial rotationLegs;

    [SerializeField]
    private Image image;

    [SerializeField]
    private TextMeshProUGUI text;

    [SerializeField]
    private PlayableDirector playableDirector;

    public float TutorialTimer;

    public Ease ease;

    [Header("∆©≈‰∏ÆæÛ ≈ÿΩ∫∆Æ")]
    [SerializeField]
    private string tutorialText;
    [SerializeField]
    private string tutorialText2;
    private float clickCount =0f;
    public  Image[] sliderSprite;
    public  TextMeshProUGUI skipingText;
    public  Slider slider;

    SkillManager skill;

    private void Start()
    {
        skill = FindAnyObjectByType<SkillManager>();
        dead.Dead += NextScene;

        if (skill.currentCharData.skillType.ToString() == "Chicken")
        {
            prevEgg.GetComponent<SpriteRenderer>().sprite = sss[0];
        }
        else if (skill.currentCharData.skillType.ToString() == "Ogolgye")
        {
            prevEgg.GetComponent<SpriteRenderer>().sprite = sss[1];
        }
        else if(skill.currentCharData.skillType.ToString() == "Phoenix")
        {
            prevEgg.GetComponent<SpriteRenderer>().sprite = sss[2];
        }
        else if(skill.currentCharData.skillType.ToString() == "Toothless")
        {
            prevEgg.GetComponent<SpriteRenderer>().sprite = sss[3];
        }
    }

    private void NextScene()
    {
        StartCoroutine(EndTimer(TutorialTimer));
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            clickCount += Time.deltaTime;
            sliderSprite[0].DOFade(1, 1);
            sliderSprite[1].DOFade(1, 1);
            skipingText.DOFade(1, 1);
        }
        else if (!Input.GetMouseButton(0) && clickCount > 1)
        {
            clickCount -= Time.deltaTime;
            sliderSprite[0].DOFade(0, 1);
            sliderSprite[1].DOFade(0, 1);
            skipingText.DOFade(0, 1);
        }
        else
        {
            sliderSprite[0].DOFade(0, 1);
            sliderSprite[1].DOFade(0, 1);
            skipingText.DOFade(0, 1);
        }

        slider.value = clickCount;
    }

    public void SliderUpdate()
    {
        print("«œ«œ ΩΩ∂Û¿Ã¥ı Ω¥øı");
        if (slider.value == slider.maxValue)
            SceneManager.LoadScene(2);

    }

    public void TutorialStart()
    {
        egg.SetActive(true);
        prevEgg.SetActive(false);
        text.text = tutorialText;
        text.DOFade(1, 0.5f).SetEase(ease);
        StartCoroutine(EndTimer(TutorialTimer));
    }

    public void TutorialENd()
    {
        text.text = tutorialText2;
        text.DOFade(1, 0.5f);
        StartCoroutine(EndTimerTwo(TutorialTimer));
    }

    private IEnumerator EndTimerTwo(float tutorialTimer)
    {
        yield return new WaitForSeconds(tutorialTimer);
        text.text = "";
        image.DOFade(1,1).WaitForCompletion();
        yield return new WaitForSeconds(tutorialTimer);
        SceneManager.LoadScene(2);
    }

    private IEnumerator EndTimer(float endTimer)
    {
        yield return new WaitForSeconds(endTimer);
        text.text = "";
        playableDirector.Play();
        dead.enabled = false;
        tilt.enabled = false;
        rotationLegs.enabled = false;
    }
}
