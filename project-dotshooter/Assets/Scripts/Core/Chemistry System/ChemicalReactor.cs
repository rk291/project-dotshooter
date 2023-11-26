using System.Collections.Generic;
using UnityEngine;

public class ChemicalReactor
{
    [SerializeField] private ChemicalType chemicalType;
    public StatusEffects currentStatus;
    public List<Chemical> chemicalStack = new List<Chemical>(); // TO DO: Change this to an array of 3 elements later.
    public bool isReacting = false;

    public ChemicalReactor()
    {
        chemicalStack.Add(new Chemical(ChemicalType.Neutral));
        chemicalStack.Add(new Chemical(ChemicalType.Neutral));
        chemicalStack.Add(new Chemical(ChemicalType.Neutral));
    }

    public void React()
    {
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
