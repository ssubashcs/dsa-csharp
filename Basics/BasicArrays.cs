internal static class BasicArrays
{
    internal static void Execute()
    {
        Console.WriteLine(SumOfArrayElements([1,2,3,4,5]));
    }

    /// <summary> Approach: Traverse the array and accumulate each element into a running sum. </summary>
    /// <remarks> Pattern: Basic Traversal <br/>
    /// Time: <c>O(n)</c> | Space: O(1) </remarks>
    private static int SumOfArrayElements(int[] arr)
    {
        int sum = 0;

        foreach (int num in arr)
        {
            sum += num;
        }

        return sum;
    }
}