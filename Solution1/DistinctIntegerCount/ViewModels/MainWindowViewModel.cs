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
    
    public string Greeting { get; set; }
        
       
}
