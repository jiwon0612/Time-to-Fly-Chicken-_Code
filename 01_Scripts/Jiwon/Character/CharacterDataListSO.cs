using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Character/CharList")]
public class CharacterDataListSO : ScriptableObject
{
    public List<CharacterDataSO> characterList;
}
