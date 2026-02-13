namespace FibonacciTextReaderTest;

using HW3;

/// <summary>
/// 
/// </summary>
public class FibonacciTests
{
    [Test]
    public void NormalCaseFirstReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(10);
        Assert.That(reader.ReadLine(), Is.EqualTo("1: 0"));
    }
    
    [Test]
    public void NormalCaseSecondReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(10);
        reader.ReadLine();
        Assert.That(reader.ReadLine(), Is.EqualTo("2: 1"));
    }
    
    [Test]
    public void NormalCaseFibReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(10);
        reader.ReadLine(); // 0
        reader.ReadLine(); // 1
        reader.ReadLine(); // 1
        reader.ReadLine(); // 2
        Assert.That(reader.ReadLine(), Is.EqualTo("5: 3"));
    }

    [Test]
    public void NormalCaseReadToEnd()
    {
        FibonacciTextReader reader = new FibonacciTextReader(7);
        Assert.That(reader.ReadToEnd(), Is.EqualTo("1: 0\n2: 1\n3: 1\n4: 2\n5: 3\n6: 5\n7:8\n"));
    }

    [Test]
    public void NormalCaseFullReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(3);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(reader.ReadLine(), Is.EqualTo("1: 0"));
            Assert.That(reader.ReadLine(), Is.EqualTo("2: 1"));
            Assert.That(reader.ReadLine(), Is.EqualTo("3: 1"));
        }
    }
    
    [Test]
    public void EdgeCaseReadLine()
    {
        FibonacciTextReader reader = new FibonacciTextReader(0);
        Assert.That(reader.ReadLine(), Is.EqualTo(string.Empty));
    }
    
    [Test]
    public void EdgeCaseReadTooManyLines()
    {
        FibonacciTextReader reader = new FibonacciTextReader(2);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(reader.ReadLine(), Is.EqualTo("1: 0"));
            Assert.That(reader.ReadLine(), Is.EqualTo("2: 1"));
            Assert.That(reader.ReadLine(), Is.EqualTo(string.Empty));
        }
    }
    
    [Test]
    public void EdgeCaseReadToEnd()
    {
        FibonacciTextReader reader = new FibonacciTextReader(0);
        Assert.That(reader.ReadToEnd(), Is.EqualTo(string.Empty));
    }
    
    [Test]
    public void ExceptionalCaseReadLine()
    {
        FibonacciTextReader reader = null;
        Assert.Throws<NullReferenceException>(() =>
        {
            reader.ReadLine();
        });
    }
    
    [Test]
    public void ExceptionalCaseReadToEnd()
    {
        FibonacciTextReader reader = null;
        Assert.Throws<NullReferenceException>(() =>
        {
            reader.ReadToEnd();
        });
    }
}