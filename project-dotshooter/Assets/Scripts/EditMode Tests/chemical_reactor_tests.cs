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
    public void chemical_reactor_should_neutralize_water_when_fire_added()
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
    public void chemical_reactor_should_neutralize_fire_when_water_added()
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

    [Test]
    public void chemical_reactor_should_not_react_with_neutral_present()
    {
        //Arrange
        ChemicalReactor reactor = new ChemicalReactor();
        Chemical fireChem1 = new Chemical(ChemicalType.Fire);
        Chemical fireChem2 = new Chemical(ChemicalType.Fire);
        ConfirmReactorIsNeutral(reactor);

        //Act
        reactor.AddChemical(fireChem1);
        reactor.AddChemical(fireChem2);

        //Assert
        Assert.AreEqual(false, reactor.isReacting);
    }

    [Test]
    public void chemical_reactor_should_react_without_neutral_present()
    {
        //Arrange
        ChemicalReactor reactor = new ChemicalReactor();
        Chemical fireChem1 = new Chemical(ChemicalType.Fire);
        Chemical fireChem2 = new Chemical(ChemicalType.Fire);
        Chemical fireChem3 = new Chemical(ChemicalType.Fire);
        ConfirmReactorIsNeutral(reactor);
        
        //Act
        reactor.AddChemical(fireChem1);
        reactor.AddChemical(fireChem2);
        reactor.AddChemical(fireChem3);

        //Assert
        Assert.AreEqual(true, reactor.isReacting);
    }

    [Test]
    public void chemical_reactor_set_ablaze_by_three_fire_chemicals()
    {
        //Arrange
        ChemicalReactor reactor = new ChemicalReactor();
        Chemical fireChem1 = new Chemical(ChemicalType.Fire);
        Chemical fireChem2 = new Chemical(ChemicalType.Fire);
        Chemical fireChem3 = new Chemical(ChemicalType.Fire);
        ConfirmReactorIsNeutral(reactor);

        //Act
        reactor.AddChemical(fireChem1);
        reactor.AddChemical(fireChem2);
        reactor.AddChemical(fireChem3);

        //Assert
        Assert.AreEqual(StatusEffects.Ablaze, reactor.currentStatus);
    }

}
