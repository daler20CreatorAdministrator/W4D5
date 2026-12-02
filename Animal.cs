public abstract class Animal:ISwim, IFly
{
   public List<Animal> animals =new List<Animal>();
    public string? Name{get; set;}
    public int Age{get; set;}

public Animal(){}
public Animal(string name)
    {
        Name=name;
    }
    public Animal(int a)
    {
        Age=a;
    }
    public Animal(string name, int age)
    {
        Name=name;
        Age=age;
    }
    public abstract string MakeSound();
    public virtual void Describe()
    {
        System.Console.WriteLine(Name); 
        System.Console.WriteLine(Age); 
        
    }

    public void ISwiming()
    {
        System.Console.WriteLine($"{Name} can fly absalutly");
    }

    public void IsFly()
    {
        System.Console.WriteLine($"{Name} can swim absalutly");
    }
}