using NUnit.Framework;

using System;
using TestApp.Store;

namespace TestApp.UnitTests;

public class ArticleTests
{
    Article _article;

    [SetUp]
    public void SetUp()
    {
        _article = new Article();
    }

    [Test]
    public void Test_AddArticles_ReturnsArticleWithCorrectData()
    {
        string[] articles = new string[]
        {
            "Article1 Content1 Author1",
            "Article2 Content2 Author2",
            "Article3 Content3 Author3",
        };

        string firstArticle = "Article1";
        string secondContent = "Content2";
        string thirdAuthor = "Author3";

        Article result = _article.AddArticles(articles);

        Assert.That(articles.Length, Is.EqualTo(3));

        Assert.That(result.ArticleList[0].Title, Is.EqualTo(firstArticle));
        Assert.That(result.ArticleList[1].Content, Is.EqualTo(secondContent));
        Assert.That(result.ArticleList[2].Author, Is.EqualTo(thirdAuthor));

    }

    [Test]
    public void Test_AddArticles_NoInputData_ReturnsEmtpyArticle()
    {
        string[] articles = new string[] { };

        Article result = _article.AddArticles(articles);

        Assert.That(articles.Length, Is.EqualTo(0));
    }

    [Test]
    public void Test_GetArticleList_SortsArticlesByTitle()
    {

        string[] articles = new string[]
            {

            "Dilyana Pharmacy D.Viktorova",
            "Cvetislav IT C.Viktorov",
            "Veselinka Court V.Markova",

            };

        Article x = _article.AddArticles(articles);

        string expected = $"Cvetislav - IT: C.Viktorov{Environment.NewLine}Dilyana - Pharmacy: D.Viktorova{Environment.NewLine}Veselinka - Court: V.Markova";

        string result = _article.GetArticleList(x, "title");

        Assert.That(result, Is.EqualTo(expected));

    }

    [Test]
    public void Test_GetArticleList_SortsArticlesByContent()
    {
        string[] articles = new string[]
            {

            "Dilyana Pharmacy D.Viktorova",
            "Cvetislav IT C.Viktorov",
            "Veselinka Court V.Markova",

            };

        Article x = _article.AddArticles(articles);

        string expected = $"Veselinka - Court: V.Markova{Environment.NewLine}Cvetislav - IT: C.Viktorov{Environment.NewLine}Dilyana - Pharmacy: D.Viktorova";

        string result = _article.GetArticleList(x, "content");

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_GetArticleList_SortsArticlesByAuthor()
    {
        string[] articles = new string[]
            {

            "Dilyana Pharmacy D.Viktorova",
            "Cvetislav IT C.Viktorov",
            "Veselinka Court V.Markova",

            };

        Article x = _article.AddArticles(articles);

        string expected = $"Cvetislav - IT: C.Viktorov{Environment.NewLine}Dilyana - Pharmacy: D.Viktorova{Environment.NewLine}Veselinka - Court: V.Markova";

        string result = _article.GetArticleList(x, "author");

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Test_GetArticleList_ReturnsEmptyString_WithoutValidCriteria()
    {
        string[] articles = new string[]
            {

            "Dilyana Pharmacy D.Viktorova",
            "Cvetislav IT C.Viktorov",
            "Veselinka Court V.Markova",

            };

        Article x = _article.AddArticles(articles);


        string result = _article.GetArticleList(x, "book");

        Assert.That(result, Is.Empty);

    }
}
