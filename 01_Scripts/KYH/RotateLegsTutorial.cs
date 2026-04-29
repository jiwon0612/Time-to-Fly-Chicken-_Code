using UnityEngine;
using DG.Tweening;
using TMPro;

public class RotationLegsTutorial : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI[] text;

    private float legsRotate = 40f;
    private float legsRotatePlus = 60f;

    public SpriteRenderer[] sprites;

    [SerializeField]
    private GameObject legs;

    [Header("기울어지는 속도")]
    [SerializeField]
    private float tileSpeed;

    [Header("돌아오는 속도")]
    [SerializeField]
    private float tileReturnSpeed;
    private int randText;

    public void RotateLegs(bool left, bool right, bool leftPlus, bool rightPlus)
    {
        if (left)
        {
            legs.transform.DORotate(new Vector3(0, 0, legsRotate), tileSpeed);
            sprites[0].DOFade(1, 0.1f);
            sprites[1].DOFade(0, 0.1f);
            text[randText].DOFade(1, 0.1f);
        }
        if (right)
        {
            legs.transform.DORotate(new Vector3(0, 0, -legsRotate), tileSpeed);
            sprites[0].DOFade(1, 0.1f);
            sprites[1].DOFade(0, 0.1f);
            text[randText].DOFade(1, 0.1f);
        }
        if (leftPlus)
        {
            legs.transform.DORotate(new Vector3(0, 0, legsRotatePlus), tileSpeed);
            sprites[1].DOFade(1, 0.1f);
            sprites[0].DOFade(0, 0.1f);
            text[randText].DOFade(1, 0.1f);
        }
        if (rightPlus)
        {
            legs.transform.DORotate(new Vector3(0, 0, -legsRotatePlus), tileSpeed);
            sprites[1].DOFade(1, 0.1f);
            sprites[0].DOFade(0, 0.1f);
            text[randText].DOFade(1, 0.1f);
        }
        if (!left && !right && !leftPlus && !rightPlus)
        {
            if (randText == Random.Range(0, text.Length))
            {
                randText = Random.Range(0, text.Length);
            }



            legs.transform.DORotate(new Vector3(0, 0, 0), tileReturnSpeed);
            sprites[0].DOFade(0, 0.1f);
            sprites[1].DOFade(0, 0.1f);
            for (int i = 0; i < text.Length; i++)
            {
                text[i].DOFade(0, 0.1f);
            }
        }
    }
}
