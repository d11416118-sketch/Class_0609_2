using System;

public  class Person
{
	public virtual string GetName()
	{
		return "Person1";
    }
} 

public interface IName
{
	public string GetNumber();
}


public class  Student : Person ,IName
{
	public override string GetName()
	{
		return "Student1";
	}
	/*
    public  string GetNumber()
    {
        return "0908080808";
    }
	*/
}
public class Teacher : Person ,IName
{
	public override string GetName()
	{
		return "Teacher1";
	}
}











