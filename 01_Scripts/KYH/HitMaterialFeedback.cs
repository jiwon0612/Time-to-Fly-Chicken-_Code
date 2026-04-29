using System.Collections;
using UnityEngine;

public class HitMaterialFeedback : Feedback
{
    private readonly int isHisHash = Shader.PropertyToID("_IsHit");
    [SerializeField]
    private Material material;
    [SerializeField]
    private float damageColorTime;

    public override void PlayFeedback()
    {
        print("시");
        material.SetInt(isHisHash, 1);
        StartCoroutine(A_YA_A_Pa());
    }

    private IEnumerator A_YA_A_Pa()
    {
        yield return new WaitForSeconds(damageColorTime);
        material.SetInt(isHisHash, 0);
    }

    public override void StopFeedback()
    {

    }
}
