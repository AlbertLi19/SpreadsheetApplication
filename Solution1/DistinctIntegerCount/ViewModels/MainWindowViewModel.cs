using System.Collections.Generic;

namespace DistinctIntegerCount.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        Greeting = RunDistinctIntegers();
    }

    private string RunDistinctIntegers()
    {
        return "";
    }

    private List<int> GetRandInts()
    {
        return null;
    }

    private int DistinctIntHash(List<int> list)
    {
        return 0;
    }

    private int DistinctIntStaticStorage(List<int> list)
    {
        return 0;
    }

    private int DistinctIntSorted(List<int> list)
    {
        return 0;
    }
    
    public string Greeting { get; set; }
        
       
}
