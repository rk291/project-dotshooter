using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class chemical_reactor_tests
{

    public void ConfirmReactorIsNeutral(ChemicalReactor reactor)
    {
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[0].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[1].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[2].GetChemicalType());
    }

    // A Test behaves as an ordinary method
    [Test]
    public void chemical_reactor_fire_chemical_stack_increased()
    {
        /*
        //Arrange
        ChemicalReactor reactor = new ChemicalReactor();
        int expected = 1;
        //Act
        reactor.React(ChemicalType.Fire);
        //Assert
        Assert.AreEqual(expected, reactor.fireStack, 
            message: "The chemical stack should have increased up to one, but it did not.");
        */
    }

    [Test]
    public void chemical_reactor_add_fire_to_chemical_stack()
    {
        //Arrange
        ChemicalReactor reactor = new ChemicalReactor();
        Chemical chemical = new Chemical(ChemicalType.Fire);
        ConfirmReactorIsNeutral(reactor);

        //Act
        reactor.AddChemical(chemical);

        //Assert
        Assert.Contains(chemical, reactor.chemicalStack);
        Assert.AreEqual(ChemicalType.Fire, reactor.chemicalStack[0].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[1].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[2].GetChemicalType());
    }

    [Test]
    public void chemical_reactor_add_fire_to_chemical_stack_with_water_in_it()
    {
        //Arrange
        ChemicalReactor reactor = new ChemicalReactor();
        Chemical water_chemical = new Chemical(ChemicalType.Water);
        Chemical fire_chemical = new Chemical(ChemicalType.Fire);
        ConfirmReactorIsNeutral(reactor);
        reactor.AddChemical(water_chemical);

        //Act
        reactor.AddChemical(fire_chemical);

        //Assert
        Assert.AreEqual(ChemicalType.Fire, reactor.chemicalStack[0].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[1].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[2].GetChemicalType());
    }

    [Test]
    public void chemical_reactor_add_water_to_chemical_stack_with_fire_in_it()
    {
        //Arrange
        ChemicalReactor reactor = new ChemicalReactor();
        Chemical water_chemical = new Chemical(ChemicalType.Water);
        Chemical fire_chemical = new Chemical(ChemicalType.Fire);
        ConfirmReactorIsNeutral(reactor);
        reactor.AddChemical(fire_chemical);

        //Act
        reactor.AddChemical(water_chemical);

        //Assert
        Assert.AreEqual(ChemicalType.Water, reactor.chemicalStack[0].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[1].GetChemicalType());
        Assert.AreEqual(ChemicalType.Neutral, reactor.chemicalStack[2].GetChemicalType());
    }


}
