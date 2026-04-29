using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] backgroundRenderers; // 배경 SpriteRenderer 배열
    [SerializeField] private Sprite[] backgroundSprites; // 변경될 배경 스프라이트 배열
    [SerializeField] private float backgroundSpeed = 0.5f; // 배경 이동 속도
    [SerializeField] private Vector2 screenBounds; // 화면의 경계를 계산
    [SerializeField] private float backgroundWidth; // 배경 이미지의 폭
    [SerializeField] private bool isScrolling = true; // 배경 스크롤링 상태
    [SerializeField] private DeadLine _deadLine;

    private void Awake()
    {
        _deadLine = GameObject.Find("Player").GetComponentInChildren<DeadLine>();
    }

    private void Start()
    {
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        backgroundWidth = backgroundRenderers[0].bounds.size.x;
        ResetBackground();
    }

    private void OnEnable()
    {
        _deadLine.Dead += StopBackgroundScroll;
    }

    private void OnDisable()
    {
        _deadLine.Dead -= StopBackgroundScroll;
    }

    private void Update()
    {
        if (isScrolling)
        {
            foreach (var renderer in backgroundRenderers)
            {
                renderer.transform.Translate(Vector3.left * backgroundSpeed * Time.deltaTime);

                if (renderer.transform.position.x < -screenBounds.x - backgroundWidth)
                {
                    float newXPosition = renderer.transform.position.x + 3f * backgroundWidth;
                    renderer.transform.position = new Vector3(newXPosition, renderer.transform.position.y, renderer.transform.position.z);
                }
            }
        }   
    }

    public void ChangeBackground(int index)
    {
        if (index < backgroundSprites.Length)
        {
            foreach (var renderer in backgroundRenderers)
            {
                renderer.sprite = backgroundSprites[index];
            }
        }
    }

    public void StopBackgroundScroll()
    {
        isScrolling = false;
    }

    private void ResetBackground()
    {
        isScrolling = true;
        ArrangeBackgrounds();
    }

    private void ArrangeBackgrounds()
    {
        float totalWidth = 0;
        for (int i = 0; i < backgroundRenderers.Length; i++)
        {
            Vector3 newPosition = new Vector3(totalWidth, 0, 0);
            backgroundRenderers[i].transform.position = newPosition;
            totalWidth += backgroundRenderers[i].bounds.size.x;
        }
    }
}
