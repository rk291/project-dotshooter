using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Status Recipe", menuName = "ScriptableObjects/StatusEffectRecipes")]
public class StatusEffectRecipe : ScriptableObject
{
    public List<ChemicalType> recipe = new List<ChemicalType>();
    public ChemicalType[] recipes;
}
