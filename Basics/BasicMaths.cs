internal static class BasicMaths
{
    internal static void Execute()
    {
        Console.WriteLine(CountDigits(275));
    }

    /// <summary> Count all digits of a number. <br/>
    /// Approach: Repeatedly divide the number by 10 to eliminate its digits one by one 
    /// while incrementing the counter. </summary>
    /// <remarks> Pattern: Basic Traversal <br/>
    /// Time: <c>O(log n)</c> | Space: O(1) </remarks>
    private static int CountDigits(int num)
    {
        if (num == 0) return 1;

        int count = 0;

        while (num > 0)
        {
            num /= 10;

            count++;
        }

        return count;
    }
}