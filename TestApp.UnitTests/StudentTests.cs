using NUnit.Framework;

using System;
using System.Runtime.InteropServices;

namespace TestApp.UnitTests;

public class StudentTests
{
    private Student _student;

    [SetUp]
    public void SetUp()
    {
        this._student = new Student();
    }

 
    [Test]
    public void Test_AddAndGetByCity_ReturnsStudentsInCity_WhenCityExists()
    {
       
        string[] students = { "John Doe 25 Sofia", "Jane Smith 22 Varna", "Alice Johnson 20 Sofia" };
        string expected = $"John Doe is 25 years old.{Environment.NewLine}Alice Johnson is 20 years old.";

        string result = _student.AddAndGetByCity(students, "Sofia");

       Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_AddAndGetByCity_ReturnsEmptyString_WhenCityDoesNotExist()
    {
        string[] students = { "John Doe 25 Sofia", "Jane Smith 22 Varna", "Alice Johnson 20 Sofia" };
        string expected = string.Empty;

        string result = _student.AddAndGetByCity(students, "Razgrad");

        Assert.That(result , Is.EqualTo(expected));

    }

    [Test]
    public void Test_AddAndGetByCity_ReturnsEmptyString_WhenNoStudentsGiven()
    {
        string[] students = { };
        string expected = string.Empty;

        string result = _student.AddAndGetByCity(students, "Sofia");
        
        Assert.That (result , Is.EqualTo(expected));
    }

    [Test]

    public void Test_AddAndGetCity_ReturnsUpdatedValues_WhenTheFirstAndLastNameAreTheSame()
    {
        string[] students = { "John Doe 25 Sofia", "John Doe 22 Varna", "Alice Johnson 20 Sofia" };

        string expected = "Alice Johnson is 20 years old.";

        string result = _student.AddAndGetByCity(students, "Sofia");

        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    
    public void Test_AddAndGetCity_ReturnsOnlyPersonFromRightTown_WhenTheFirstAndLastNameAreTheSameButTheTownIsDifferent()
    {
        string[] students = { "John Doe 25 Sofia", "John Doe 22 Varna", "Alice Johnson 20 Sofia" };
        string expected = "Alice Johnson is 20 years old.";

        string result = _student.AddAndGetByCity(students, "Sofia");

        Assert.That(result, Is.EqualTo(expected));

    }
}
