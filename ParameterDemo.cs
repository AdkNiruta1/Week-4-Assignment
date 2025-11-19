//Task3
public class ParameterDemo
{
    // increasing method using ref
    public void Increase(ref int number)
    {
        number += 10;
    }

    // gettinfullname method using out
    public void GetFullName(out String fullname)
    {
        fullname = "Niruta";
    }

    // sumAll method using params
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
                sum += num;
            }

            return sum;
        }
    }



