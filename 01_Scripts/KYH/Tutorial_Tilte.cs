using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

public class Tutorial_Tilte : MonoBehaviour
{
    private Health health;
    private DeadLine dead;
    private RotationLegs rotation;

    private Vector3 jjackDir;

    [Header("속도 설정값")]
    [SerializeField]
    private float rotateSpeed;

    [Header("가속도 제한")]
    [SerializeField]
    private float angleLimit;

    [Header("회전력")]
    [SerializeField]
    private float rotateMinPower;
    [SerializeField]
    private float rotateMaxPower;

    [Header("하드모드 진행시간")]
    [SerializeField]
    private float hardcoreTime = 2f;

    [Header("다리가 돌아가는 각도")]
    //[SerializeField]
    //private float minRight;
    //[SerializeField]
    //private float maxRight;
    //[SerializeField]
    //private float minLeft;
    //[SerializeField]
    //private float maxLeft;


    private float prevRotate = 0f;
    private float curretRotate = 0f;
    private float count = 0.3f;
    private float min = 0f;
    private float max = 0.5f;

    [SerializeField]
    private Volume volume;

    [Header("돌기 시작")]
    public bool isRotateStart;

    private void Awake()
    {
        health = FindAnyObjectByType<Health>();
        dead = GetComponent<DeadLine>();
        rotation = GetComponent<RotationLegs>();
    }

    private void Start()
    {
        dead.Dead += TryStop;
        jjackDir = new Vector3(0, 0, Random.Range(-1, 1));
    }

    private void TryStop()
    {
        GetComponent<Tilted>().enabled = false;
        Reset();
        jjackDir = Vector3.zero;
    }

    public void SetCenter()
    {
        transform.eulerAngles = Vector3.zero;
    }

    public void TryHardcore()
    {
        rotateSpeed = 0.5f;
        angleLimit = 5f;

        StartCoroutine(Rotation(hardcoreTime));
        StartCoroutine(HardcoreTimeRoutine(hardcoreTime));
    }

    private IEnumerator Rotation(float waitSecond)
    {
        if (volume.profile.TryGet(out Vignette vignette))
        {
            DOTween.Clear();
            yield return
            DOTween.To(() => vignette.intensity.value, x => vignette.intensity.value = x, max, waitSecond / 2).WaitForCompletion();
            DOTween.To(() => vignette.intensity.value, x => vignette.intensity.value = x, min, waitSecond / 2).WaitForCompletion();
        }
    }

    private IEnumerator HardcoreTimeRoutine(float hardcoreTime)
    {
        yield return new WaitForSeconds(hardcoreTime);
        rotateSpeed = 0.3f;
        angleLimit = 4f;
        health.ResetHealth();
        StopAllCoroutines();
    }

    private void Update()
    {
        if (isRotateStart)
        {
            DebugAlim();
            RotateDir();
            transform.Rotate(jjackDir * rotateSpeed);
        }
    }

    private void DebugAlim()
    {
        dead.Rotate((transform.rotation.eulerAngles.z > 90f && transform.rotation.eulerAngles.z <= 179f) || (transform.rotation.eulerAngles.z < 270f && transform.rotation.eulerAngles.z > 179f));
        rotation.RotateLegs((transform.rotation.eulerAngles.z > 30f && transform.rotation.eulerAngles.z < 51f), (transform.rotation.eulerAngles.z < 360f - 30f && transform.rotation.eulerAngles.z > 360f - 51f), (transform.rotation.eulerAngles.z > 52f && transform.rotation.eulerAngles.z < 89f), (transform.rotation.eulerAngles.z < 360f - 52f && transform.rotation.eulerAngles.z > 360f - 89f));
        if (jjackDir == Vector3.zero)
        {
            count -= Time.deltaTime;
            if (count < 0)
            {
                jjackDir = new Vector3(0, 0, Random.Range(-0.5f, 0.5f));
            }
        }
        else
        {
            count = 1f;
        }
    }

    private void RotateDir()
    {
        if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
        {
            Debug.Log("어허 그런 거 안 됩니다");
        }
        else
        {
            if (Input.GetKey(KeyCode.A))
                Direction(Random.Range(rotateMinPower, rotateMaxPower));
            if (Input.GetKey(KeyCode.D))
                Direction(Random.Range(-rotateMinPower, -rotateMaxPower));
        }
    }

    private void Direction(float zRotate)
    {
        curretRotate = zRotate + prevRotate;
        jjackDir = new Vector3(0, 0, curretRotate);
        if (angleLimit < Mathf.Abs(curretRotate))
        {
            Reset();
        }
        else
            prevRotate = curretRotate;
        //curretRotate = zRotate + prevRotate;
        //jjackDir = new Vector3(0, 0, curretRotate);
    }

    private void Reset()
    {
        curretRotate = 0f;
        prevRotate = 0f;
    }
}
