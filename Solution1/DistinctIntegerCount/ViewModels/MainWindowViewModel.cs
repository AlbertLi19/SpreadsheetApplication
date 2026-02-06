using System.Collections.Generic;

namespace DistinctIntegerCount.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        Greeting = RunDistinctIntegers();
    }

    public string RunDistinctIntegers()
    {
        return "";
    }

    public static List<int> GetRandInts()
    {
        return null;
    }

    public static int DistinctIntHash(List<int> list)
    {
        return 0;
    }

    public static int DistinctIntStaticStorage(List<int> list)
    {
        return 0;
    }

    public static int DistinctIntSorted(List<int> list)
    {
        return 0;
    }
    
    public string Greeting { get; set; }
        
       
}
