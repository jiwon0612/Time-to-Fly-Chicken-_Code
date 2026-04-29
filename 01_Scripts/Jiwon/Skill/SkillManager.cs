using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    private static SkillManager instance = null;

    public static SkillManager Instance
    {
        get
        {
            if (instance == null)
            {
                return null;
            }

            return instance;
        }
    }


    [field: SerializeField] public Skill _currentSkill { get; private set; }
    [field: SerializeField] public CharacterDataSO currentCharData { get; private set; }
    private bool isSkillAdd = false;

    private void Awake()
    {
        if (Instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }

        isSkillAdd = false;
    }

    public void Initialize(SkillType type, CharacterDataSO data)
    {
        _currentSkill = GetComponent($"{type.ToString()}Skill") as Skill;
        currentCharData = data;

    }

    public void UseCurrentSkill()
    {
        _currentSkill.UseSkill();
        Debug.Log("스킬사용");
    }
}
