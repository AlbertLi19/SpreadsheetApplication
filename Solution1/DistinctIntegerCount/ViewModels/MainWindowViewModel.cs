using System;
using System.Collections.Generic;

namespace DistinctIntegerCount.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    /// <summary>
    /// 
    /// </summary>
    public MainWindowViewModel()
    {
        Greeting = RunDistinctIntegers();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public string RunDistinctIntegers()
    {
        return "";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static List<int> GetRandInts()
    {
        List<int> list = new List<int>();
        Random rand = new Random();
        for (var i = 0; i < 10000; i++)
        {
            list.Add(rand.Next(0, 20000));
        }

        return list;
    }

    /// <summary>
    /// Gets number of distinct ints in a list by
    /// putting them into a hash set
    /// </summary>
    /// <param name="list"></param>
    /// <returns>Num of distinct ints</returns>
    /// <exception cref="NullReferenceException">Thrown if list is null</exception>
    public static int DistinctIntHash(List<int> list)
    {
        HashSet<int> hashSet = new HashSet<int>();
        foreach (int i in list)
        {
            hashSet.Add(i);
        }
        return hashSet.Count;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="list"></param>
    /// <returns></returns>
    public static int DistinctIntStaticStorage(List<int> list)
    {
        return 0;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="list"></param>
    /// <returns></returns>
    public static int DistinctIntSorted(List<int> list)
    {
        return 0;
    }
    
    /// <summary>
    /// 
    /// </summary>
    public string Greeting { get; set; }
        
       
}
