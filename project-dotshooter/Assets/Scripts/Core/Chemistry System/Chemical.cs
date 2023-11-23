using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chemical 
{
    private ChemicalType chemicalType;
    public Chemical(ChemicalType chemicalType)
    {
        this.chemicalType = chemicalType;
    }

    public void ChangeChemicalType(ChemicalType chemicalType)
    {
        this.chemicalType = chemicalType;
    }

    public ChemicalType GetChemicalType()
    {
        return chemicalType;
    }
}
