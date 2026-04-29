using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JumpGage : MonoBehaviour
{
    public Slider jumpGage;

    public void SliderUI(float args)
    {
        jumpGage.value = args;
    }
}
