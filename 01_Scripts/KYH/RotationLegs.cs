using UnityEngine;
using DG.Tweening;

public class RotationLegs : MonoBehaviour
{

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

    public void RotateLegs(bool left , bool right, bool leftPlus, bool rightPlus)
    {
        if (left)
        {
            legs.transform.DORotate(new Vector3(0, 0, legsRotate), tileSpeed);
            sprites[0].DOFade(1,0.1f);
            sprites[1].DOFade(0, 0.1f);
        }
        if (right)
        {
            legs.transform.DORotate(new Vector3(0, 0, -legsRotate), tileSpeed);
            sprites[0].DOFade(1, 0.1f);
            sprites[1].DOFade(0, 0.1f);
        }
        if (leftPlus)
        {
            legs.transform.DORotate(new Vector3(0, 0, legsRotatePlus), tileSpeed);
            sprites[1].DOFade(1, 0.1f);
            sprites[0].DOFade(0, 0.1f);
        }
        if (rightPlus)
        {
            legs.transform.DORotate(new Vector3(0, 0, -legsRotatePlus), tileSpeed);
            sprites[1].DOFade(1, 0.1f);
            sprites[0].DOFade(0, 0.1f);
        }
        if (!left && !right && !leftPlus && !rightPlus)
        {
            
            legs.transform.DORotate(new Vector3(0, 0, 0), tileReturnSpeed);
            sprites[0].DOFade(0, 0.1f);
            sprites[1].DOFade(0, 0.1f);
        }
    }
}
