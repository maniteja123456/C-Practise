public class Count_Digits
{
    public int Count(int n)
    {
        if (n == 0)
        {
            return 0;
        }

        int count = 0;
        string digits = n.ToString().TrimStart('-');

        foreach (char digitChar in digits)
        {
            int digit = digitChar - '0';

            if (digit != 0 && n % digit == 0)
            {
                count++;
            }
        }

        return count;
    }
}
