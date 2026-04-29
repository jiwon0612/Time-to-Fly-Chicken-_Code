using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;
using UnityEngine.Rendering;

public class Tutorial_Tilt : MonoBehaviour
{
    private DeadLineTutorial dead;
    private RotationLegsTutorial rotation;
    private SkillManager manager;

    [SerializeField]
    private SpriteRenderer sprite;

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


    private float prevRotate = 0f;
    private float curretRotate = 0f;
    private float count = 0.3f;

    [Header("돌기 시작")]
    public bool isRotateStart;

    private void Awake()
    {
        manager = FindAnyObjectByType<SkillManager>();
        dead = GetComponent<DeadLineTutorial>();
        rotation = GetComponent<RotationLegsTutorial>();
    }
    private void Start()
    {
        dead.Dead += TryStop;
        jjackDir = new Vector3(0, 0, Random.Range(-1, 1));

        sprite.sprite = manager.currentCharData.firstSprite;
    }

    private void TryStop()
    {
        GetComponent<Tutorial_Tilt>().enabled = false;
        Reset();
        jjackDir = Vector3.zero;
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

