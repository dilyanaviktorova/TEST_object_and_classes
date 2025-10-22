using NUnit.Framework;

using System;
using System.Collections.Generic;

namespace TestApp.UnitTests;

public class PersonTests
{
    Person _person;

    [SetUp]

    public void SetUp()
    {
        _person = new Person();
    }

    [Test]
    public void Test_AddPeople_ReturnsListWithUniquePeople()
    {
    
        string[] peopleData = { "Alice A001 25", "Bob B002 30", "Alice A001 35" };

        List<Person> resultPeopleList = this._person.AddPeople(peopleData);

        List<Person> expectedPeopleList = new List<Person>()
        {
            {new Person() { Name = "Alice", Id = "A001", Age = 35} },
            {new Person() { Name = "Bob", Id = "B002", Age = 30} }
        };
        Assert.That(resultPeopleList, Has.Count.EqualTo(2));
        for (int i = 0; i < resultPeopleList.Count; i++)
        {
           Assert.That(resultPeopleList[i].Name, Is.EqualTo(expectedPeopleList[i].Name));
           Assert.That(resultPeopleList[i].Id, Is.EqualTo(expectedPeopleList[i].Id));
        }
    }

 
    [Test]
    public void Test_AddPeople_Returns_WithDiffNamesButSameId()
    {

        string[] peopleData = { "Dilyana A001 25", "Bob B002 30", "Alice A001 35" };

        List<Person> resultPeopleList = this._person.AddPeople(peopleData);

        List<Person> expectedPeopleList = new List<Person>()
        {
            {new Person() { Name = "Alice", Id = "A001", Age = 35} },
            {new Person() { Name = "Bob", Id = "B002", Age = 30} }
        };
        Assert.That(resultPeopleList, Has.Count.EqualTo(2));
        for (int i = 0; i < resultPeopleList.Count; i++)
        {
            Assert.That(resultPeopleList[i].Name, Is.EqualTo(expectedPeopleList[i].Name));
            Assert.That(resultPeopleList[i].Id, Is.EqualTo(expectedPeopleList[i].Id));
        }
    }

    [Test]
    public void Test_AddPeople_ReturnsEmptyList()
    {

        string[] peopleData = { };

        List<Person> resultPeopleList = this._person.AddPeople(peopleData);

        Assert.That(resultPeopleList.Count, Is.EqualTo(0));
        Assert.That(resultPeopleList, Is.Empty);

    }


    [Test]
    public void Test_GetByAgeAscending_SortsPeopleByAge()
    {
        List<Person> peopleList = new List<Person>()
        {
            {new Person() { Name = "Alice", Id = "A001", Age = 15} },
            {new Person() { Name = "Didi", Id = "B002", Age = 30} },
            {new Person() { Name = "Bobsun", Id = "C002", Age = 10} }
        };

        string result = _person.GetByAgeAscending(peopleList);


        List<Person> expectedPeopleList = new List<Person>()
        {
            {new Person() { Name = "Bobsun", Id = "C002", Age = 10} },
            {new Person() { Name = "Alice", Id = "A001", Age = 15} },
            {new Person() { Name = "Didi", Id = "B002", Age = 30} }
            
        };

    }

    [Test]
    public void Test_GetByAgeAscending__ReturnsNonSortedList_IfTherePeopleWithSameAge()
    {
        List<Person> peopleList = new List<Person>()
        {
            {new Person() { Name = "Alice", Id = "A001", Age = 30} },
            {new Person() { Name = "Didi", Id = "B002", Age = 30} },
            {new Person() { Name = "Bobsun", Id = "C002", Age = 30} }
        };

        string result = _person.GetByAgeAscending(peopleList);


        List<Person> expectedPeopleList = new List<Person>()
        {
            {new Person() { Name = "Bobsun", Id = "C002", Age = 30} },
            {new Person() { Name = "Alice", Id = "A001", Age = 30} },
            {new Person() { Name = "Didi", Id = "B002", Age = 30} }

        };

    }
}
