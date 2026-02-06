// <copyright file="MainWindowViewModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace DistinctIntegerCount.ViewModels;

using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Main Window View.
/// </summary>
public class MainWindowViewModel : ViewModelBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// Prints statistics.
    /// </summary>
    public MainWindowViewModel()
    {
        Greeting = RunDistinctIntegers();
    }

    /// <summary>
    /// Gets or sets.
    /// </summary>
    public static string? Greeting { get; set; }

    /// <summary>
    /// Gets number of distinct ints in a list by
    /// putting them into a hash set.
    /// Can be private, only public for testing.
    /// </summary>
    /// <param name="list">List of random integers.</param>
    /// <returns>Num of distinct ints.</returns>
    /// <exception cref="NullReferenceException">Thrown if list is null.</exception>
    public static int DistinctIntHash(List<int> list)
    {
        var hashSet = new HashSet<int>();
        foreach (var i in list)
        {
            hashSet.Add(i);
        }

        return hashSet.Count;
    }

    /// <summary>
    /// Count every value in list, then check every value
    /// to see if it has already been counted to the left.
    /// Can be private, only public for testing.
    /// </summary>
    /// <param name="list">List of random ints.</param>
    /// <returns>Returns distinct ints in list.</returns>
    /// <exception cref="NullReferenceException">Exception if list is null.</exception>
    public static int DistinctIntStaticStorage(List<int> list)
    {
        int distinct = list.Count;
        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                if (list[i] != list[j])
                {
                    continue;
                }

                // Remove the next dupe to the right if it exists
                distinct--;
                break;
            }
        }

        return distinct;
    }

    /// <summary>
    /// Counts every value in list, then removes the ones
    /// that have a dupe to its left.
    /// Can be private, only public for testing.
    /// </summary>
    /// <param name="list">List of random ints.</param>
    /// <returns>Number of random ints.</returns>
    public static int DistinctIntSorted(List<int> list)
    {
        list.Sort();
        var distinct = list.Count;
        for (var i = 0; i < list.Count - 1; i++)
        {
            // Every element that has a dupe to its left has already
            // been counted.
            if (list[i] == list[i + 1])
            {
                distinct--;
            }
        }

        return distinct;
    }

    /// <summary>
    /// Returns string to be displayed.
    /// </summary>
    /// <returns>String of method results.</returns>
    private static string RunDistinctIntegers()
    {
        var result = new StringBuilder("1. HashSet method: ");
        var list = GetRandInts();
        result.Append(DistinctIntHash(list));
        result.Append(" unique numbers.\n");
        result.Append("We first need to insert every single element into the hash set, ");
        result.Append("which takes n times. \nInsertion into a hash set is O(1) time, since ");
        result.Append("hash sets automatically handle duplicate checks. \nn * 1 = n, so the time ");
        result.Append("complexity of transferring the list to the hashset is O(N). \nThe hash set ");
        result.Append("also has a counter of the number of distinct elements in the list, so ");
        result.Append("getting the size takes constant time, \nO(1) + O(N) = O(N), and the size ");
        result.Append("of the hash set is the number of distinct elements in the list, so O(N).\n");
        result.Append("2. O(1) storage method: ");
        result.Append(DistinctIntStaticStorage(list));
        result.Append(" unique numbers.\n");
        result.Append("3. Sorted method: ");
        result.Append(DistinctIntSorted(list));
        result.Append(" unique numbers.\n");
        return result.ToString();
    }

    /// <summary>
    /// Gets a list of 10000 ints between 1 and 20000, inclusive.
    /// </summary>
    /// <returns>Returns list of random ints.</returns>
    private static List<int> GetRandInts()
    {
        List<int> list = new List<int>();
        Random rand = new Random();
        for (var i = 0; i < 10000; i++)
        {
            list.Add(rand.Next(0, 20000));
        }

        return list;
    }
}
