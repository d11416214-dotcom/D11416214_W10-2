using System;

public interface IData
{
    public string GetData();

}
public interface ICard
{
    public string GetCard();

}
public interface IName : IData, ICard
{
    public string GetName();

}
public class Person : IName
{
    public string GetData()
    {
        return "Data";
    }
    public string GetName() 
    {
        return "Name";
    }
    public string GetCard() 
    {
        return "Card";
    }
}
public class Student :Person, ICard
{
  
}  