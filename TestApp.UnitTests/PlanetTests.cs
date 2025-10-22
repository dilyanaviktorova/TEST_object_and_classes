using NUnit.Framework;

using System;

namespace TestApp.UnitTests;

public class PlanetTests
{
    Planet _planet;

    [SetUp]
    public void SetUp()
    {
        _planet = new Planet("Saturn", 12742,149_600_000, 1);
    }

    [Test]
    public void Test_CalculateGravity_ReturnsCorrectCalculation()
    {
        double mass = 1000;
        double expected = mass * 6.67430e-11 / Math.Pow(_planet.Diameter / 2, 2);
        double result = _planet.CalculateGravity(mass);

        Assert.That(result, Is.EqualTo(expected));  
        
    }

    [Test]
    public void Test_GetPlanetInfo_ReturnsCorrectInfo()
    {
       string expected = $"Planet: Saturn{Environment.NewLine}Diameter: 12742 km{Environment.NewLine}Distance from the Sun: 149600000 km{Environment.NewLine}Number of Moons: 1";

        string result = _planet.GetPlanetInfo();

        Assert.That(result, Is.EqualTo(expected));
    }
}
