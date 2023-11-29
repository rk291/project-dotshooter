using System.Collections.Generic;
using UnityEngine;

public class ChemicalReactor
{
    [SerializeField] private ChemicalType chemicalType;
    public StatusEffects currentStatus;
    public List<Chemical> chemicalStack = new List<Chemical>(); // TO DO: Change this to an array of 3 elements later.
    public bool isReacting = false;

    Dictionary<(ChemicalType, ChemicalType, ChemicalType), StatusEffects> recipes = new Dictionary<(ChemicalType, ChemicalType, ChemicalType), StatusEffects>();
    (ChemicalType, ChemicalType, ChemicalType) ablazeRecipe = (new Chemical(ChemicalType.Fire).GetChemicalType(), new Chemical(ChemicalType.Fire).GetChemicalType(), new Chemical(ChemicalType.Fire).GetChemicalType());
    public void InitializeDictionary()
    {
        recipes.Add(ablazeRecipe, StatusEffects.Ablaze);
    }

    public ChemicalReactor()
    {
        chemicalStack.Add(new Chemical(ChemicalType.Neutral));
        chemicalStack.Add(new Chemical(ChemicalType.Neutral));
        chemicalStack.Add(new Chemical(ChemicalType.Neutral));
    }

    public void React()
    {
        InitializeDictionary();
        (ChemicalType, ChemicalType, ChemicalType) currentStackRecipe = (chemicalStack[0].GetChemicalType(), chemicalStack[1].GetChemicalType(), chemicalStack[2].GetChemicalType());
        currentStatus = recipes[currentStackRecipe];
        isReacting = true;
    }

    public void AddChemical(Chemical chemical)
    {
        List<Chemical> tempStack = new List<Chemical>();
        tempStack.Add(chemical);
        tempStack.Add(chemicalStack[0]);
        tempStack.Add(chemicalStack[1]);
        chemicalStack.Clear();
        foreach(Chemical c in tempStack) 
        {
            CheckForNeutralization(chemical);
            chemicalStack.Add(c);
        }
        foreach(Chemical c in chemicalStack)
        {
            if (c.GetChemicalType() == ChemicalType.Neutral)
                return;
        }
        React();
    }

    public void CheckForNeutralization(Chemical neutralizer)
    {
        if (neutralizer.GetChemicalType() == ChemicalType.Fire) // Fire neutralizes all water chemicals
            NeutralizeChemicalsInStack(ChemicalType.Water);
        else if (neutralizer.GetChemicalType() == ChemicalType.Water) // Water neutralizes all fire chemicals
            NeutralizeChemicalsInStack(ChemicalType.Fire);
    }

    private void NeutralizeChemicalsInStack(ChemicalType type) 
    {
        foreach(Chemical c in chemicalStack)
        {
            if (c.GetChemicalType() == type)
                c.ChangeChemicalType(ChemicalType.Neutral);
        }
    }

}
