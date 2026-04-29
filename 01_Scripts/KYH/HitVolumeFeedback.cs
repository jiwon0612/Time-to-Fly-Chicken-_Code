using UnityEngine.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

public class HitVolumeFeedback : Feedback
{
    [SerializeField]
    private Volume volume;
    private float min = 0f;
    private float max = 0.5f;

    public override void PlayFeedback()
    {
        Volume();
    }

    public override void StopFeedback()
    {

    }

    public void Volume()
    {
        Vignette vignette;

        if(volume.profile.TryGet(out vignette))
        {
            DOTween.To(() => vignette.intensity.value, x => vignette.intensity.value = x,max,1).WaitForCompletion();
            DOTween.To(() => vignette.intensity.value, x => vignette.intensity.value = x, min, 1).WaitForCompletion();
        }
    }
}
