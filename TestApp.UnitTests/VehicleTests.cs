using NUnit.Framework;

using System;

using TestApp.Vehicle;

namespace TestApp.UnitTests;

public class VehicleTests
{
    Vehicles _vehicles;

    [SetUp]
      public void SetUp()
    {
        _vehicles = new Vehicles();
    }
    
   

    [Test]
    public void Test_AddAndGetCatalogue_ReturnsSortedCatalogue()
    {
        string[] vehicles = { "Car/Toyota/Corolla/150", "Car/Toyota/Corolla/150", "Car/Toyota/Corolla/150" };
        string expected = $"Cars:{Environment.NewLine}Toyota: Corolla - 150hp{Environment.NewLine}Toyota: Corolla - 150hp{Environment.NewLine}Toyota: Corolla - 150hp{Environment.NewLine}Trucks:";

        string result = _vehicles.AddAndGetCatalogue(vehicles);

        Assert.That(result, Is.EqualTo(expected));
      
    }

    [Test]
    public void Test_AddAndGetCatalogue_ReturnsEmptyCatalogue_WhenNoDataGiven()
    {
        string[] vehicles = { };
        string expected = $"Cars:{Environment.NewLine}Trucks:";
      
        string result = _vehicles.AddAndGetCatalogue(vehicles);

        Assert.That(result, Is.EqualTo(expected));

                
    }

    [Test]

    public void Test_AddAndGetCatalogue_ReturnsOnlyCarsAndEmptyTruckList_WhenThereAreOnlyCarsGiven ()
    {
        string[] vehicles = { "Car/Toyota/Corolla/150", "Car/Toyota/Corolla/150", "Car/Toyota/Corolla/150" };
        string expected = $"Cars:{Environment.NewLine}Toyota: Corolla - 150hp{Environment.NewLine}Toyota: Corolla - 150hp{Environment.NewLine}Toyota: Corolla - 150hp{Environment.NewLine}Trucks:";

        string result = _vehicles.AddAndGetCatalogue(vehicles);

        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]

    public void Test_AddAndGetCatalogue_ReturnsOnlyTruckAndEmptyTruckList_WhenThereAreOnlyTrucksGiven()
    {
        string[] vehicles = { "Truck/Toyota/Corolla/150", "Truck/Toyota/Corolla/150", "Truck/Toyota/Corolla/150" };
        string expected = $"Cars:{Environment.NewLine}Trucks:{Environment.NewLine}Toyota: Corolla - 150kg{Environment.NewLine}Toyota: Corolla - 150kg{Environment.NewLine}Toyota: Corolla - 150kg";

        string result = _vehicles.AddAndGetCatalogue(vehicles);

        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]

    public void Test_AddAndGetCatalogue_ReturnsOnlyCarsAndTrucksList_WhenThereIsTypeDifferentOfCarOrTruck()
    {
        string[] vehicles = { "Truck/VAN/MAN87/150", "Plane/Plane/Plane/25", "Car/Toyota/Corolla/150" };
        string expected = $"Cars:{Environment.NewLine}Toyota: Corolla - 150hp{Environment.NewLine}Trucks:{Environment.NewLine}VAN: MAN87 - 150kg";

        string result = _vehicles.AddAndGetCatalogue(vehicles);

        Assert.That(result, Is.EqualTo(expected));
    
    }

}
