public class Zoo : Animal
{
    public void AddAnimal(Animal animal)
    {
        animals.Add(animal);
    }
    public void PerformActivities()
    {
        IsFly();
        ISwiming();
        
    }
    public void PrintCapabilityReport()
    {
        
    }


}