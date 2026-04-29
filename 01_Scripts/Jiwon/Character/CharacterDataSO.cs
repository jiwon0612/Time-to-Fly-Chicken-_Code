using UnityEngine;

public enum SkillType
{
    Chicken,
    Ogolgye,
    Phoenix,
    Toothless
}

[CreateAssetMenu(menuName = "SO/Character/CharData")]
public class CharacterDataSO : ScriptableObject
{
    public string charName;
    public string charTultip;
    public SkillType skillType;

    [Header("PlayerSetting")]
    public Sprite firstSprite, secondSprite, thirdSprite, fourthSprite;

}
