// <copyright file="Tests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace DistinctIntegerCountTest;

using DistinctIntegerCount.ViewModels;

/// <summary>
/// Testing class, tests hash, sorted list, and static storage functions.
/// </summary>
[TestFixture]
public class Tests
{
    /// <summary>
    /// Tests regular sorted list in hash method.
    /// </summary>
    [Test]
    public void TestNormalCaseHash()
    {
        List<int> list = [1, 2, 3, 4];
        Assert.That(MainWindowViewModel.DistinctIntHash(list), Is.EqualTo(4));
    }

    /// <summary>
    /// Tests regular sorted list in sorted list method.
    /// </summary>
    [Test]
    public void TestNormalCaseSorted()
    {
        List<int> list = [1, 2, 3, 4];
        Assert.That(MainWindowViewModel.DistinctIntSorted(list), Is.EqualTo(4));
    }

    /// <summary>
    /// Tests regular sorted list in static storage method.
    /// </summary>
    [Test]
    public void TestNormalCaseStaticStorage()
    {
        List<int> list = [1, 2, 3, 4];
        Assert.That(MainWindowViewModel.DistinctIntStaticStorage(list), Is.EqualTo(4));
    }

    /// <summary>
    /// Tests empty list in hash method.
    /// </summary>
    [Test]
    public void TestEmptyCaseHash()
    {
        List<int> list = [];
        Assert.That(MainWindowViewModel.DistinctIntHash(list), Is.EqualTo(0));
    }

    /// <summary>
    /// Tests empty list in sorted list method.
    /// </summary>
    [Test]
    public void TestEmptyCaseSorted()
    {
        List<int> list = [];
        Assert.That(MainWindowViewModel.DistinctIntSorted(list), Is.EqualTo(0));
    }

    /// <summary>
    /// Tests empty list in static storage method.
    /// </summary>
    [Test]
    public void TestEmptyCaseStaticStorage()
    {
        List<int> list = [];
        Assert.That(MainWindowViewModel.DistinctIntStaticStorage(list), Is.EqualTo(0));
    }

    /// <summary>
    /// Tests list with one element in hash method.
    /// </summary>
    [Test]
    public void TestSingleCaseHash()
    {
        List<int> list = [4];
        Assert.That(MainWindowViewModel.DistinctIntHash(list), Is.EqualTo(1));
    }

    /// <summary>
    /// Tests list with one element in sorted list method.
    /// </summary>
    [Test]
    public void TestSingleCaseSorted()
    {
        List<int> list = [4];
        Assert.That(MainWindowViewModel.DistinctIntSorted(list), Is.EqualTo(1));
    }

    /// <summary>
    /// Tests list with one element in static storage method.
    /// </summary>
    [Test]
    public void TestSingleCaseStaticStorage()
    {
        List<int> list = [4];
        Assert.That(MainWindowViewModel.DistinctIntStaticStorage(list), Is.EqualTo(1));
    }

    /// <summary>
    /// Tests list with only duplicates in hash method.
    /// </summary>
    [Test]
    public void TestOnlyDupesHash()
    {
        List<int> list = [4, 4, 4, 4, 4, 4, 4, 4];
        Assert.That(MainWindowViewModel.DistinctIntHash(list), Is.EqualTo(1));
    }

    /// <summary>
    /// Tests list with only duplicates in static storage method.
    /// </summary>
    [Test]
    public void TestOnlyDupesStaticStorage()
    {
        List<int> list = [4, 4, 4, 4, 4, 4, 4, 4];
        Assert.That(MainWindowViewModel.DistinctIntStaticStorage(list), Is.EqualTo(1));
    }

    /// <summary>
    /// Tests list with only duplicates in sorted list method.
    /// </summary>
    [Test]
    public void TestOnlyDupesSorted()
    {
        List<int> list = [4, 4, 4, 4, 4, 4, 4, 4];
        Assert.That(MainWindowViewModel.DistinctIntSorted(list), Is.EqualTo(1));
    }

    /// <summary>
    /// Tests unsorted list in hash method.
    /// </summary>
    [Test]
    public void TestUnsortedHash()
    {
        List<int> list = [4, 8, 4, 5, 2, 6, 10, 2, 2, 5, 8, 3];
        Assert.That(MainWindowViewModel.DistinctIntHash(list), Is.EqualTo(7));
    }

    /// <summary>
    /// Tests unsorted list in sorted list method.
    /// </summary>
    [Test]
    public void TestUnsortedSorted()
    {
        List<int> list = [4, 8, 4, 5, 2, 6, 10, 2, 2, 5, 8, 3];
        Assert.That(MainWindowViewModel.DistinctIntSorted(list), Is.EqualTo(7));
    }

    /// <summary>
    /// Tests unsorted list in static storage method.
    /// </summary>
    [Test]
    public void TestUnsortedStaticStorage()
    {
        List<int> list = [4, 8, 4, 5, 2, 6, 10, 2, 2, 5, 8, 3];
        Assert.That(MainWindowViewModel.DistinctIntStaticStorage(list), Is.EqualTo(7));
    }

    /// <summary>
    /// Tests full 20000 int list in hash method.
    /// </summary>
    [Test]
    public void TestFullHash()
    {
        List<int> list = new List<int>();
        for (int i = 0; i < 8000; i++)
        {
            list.Add(i);
        }

        for (int i = 0; i < 2000; i++)
        {
            list.Add(i);
        }

        Assert.That(MainWindowViewModel.DistinctIntHash(list), Is.EqualTo(8000));
    }

    /// <summary>
    /// Tests full 20000 int list in static storage method.
    /// </summary>
    [Test]
    public void TestFullStaticStorage()
    {
        List<int> list = new List<int>();
        for (int i = 0; i < 8000; i++)
        {
            list.Add(i);
        }

        for (int i = 0; i < 2000; i++)
        {
            list.Add(i);
        }

        Assert.That(MainWindowViewModel.DistinctIntStaticStorage(list), Is.EqualTo(8000));
    }

    /// <summary>
    /// Tests full 20000 int list in sorted list method.
    /// </summary>
    [Test]
    public void TestFullSorted()
    {
        List<int> list = new List<int>();
        for (int i = 0; i < 8000; i++)
        {
            list.Add(i);
        }

        for (int i = 0; i < 2000; i++)
        {
            list.Add(i);
        }

        Assert.That(MainWindowViewModel.DistinctIntSorted(list), Is.EqualTo(8000));
    }

    /// <summary>
    /// Tests null list in hash method.
    /// </summary>
    [Test]
    public void TestExceptionHash()
    {
        List<int>? list = null;

        Assert.Throws(typeof(NullReferenceException), () => MainWindowViewModel.DistinctIntHash(list));
    }

    /// <summary>
    /// Tests null list in static storage method.
    /// </summary>
    [Test]
    public void TestExceptionStaticStorage()
    {
        List<int>? list = null;

        Assert.Throws(typeof(NullReferenceException), () => MainWindowViewModel.DistinctIntStaticStorage(list));
    }

    /// <summary>
    /// Tests null list in sorted method.
    /// </summary>
    [Test]
    public void TestExceptionSorted()
    {
        List<int>? list = null;

        Assert.Throws(typeof(NullReferenceException), () => MainWindowViewModel.DistinctIntSorted(list));
    }
}