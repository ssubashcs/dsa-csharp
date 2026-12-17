internal static class BasicStrings
{
    internal static void Execute()
    {
        
    }

    /// <summary> Reverse a String II <br/>
    /// Approach: Use two pointers from opposite ends, swapping characters until they meet. </summary>
    /// <remarks> Pattern: Two Pointers <br/>
    /// Time: <c>O(n)</c> | Space: O(1) </remarks>
    private static void ReverseString(char[] chars)
    {
        int left = 0, right = chars.Length - 1;

        while (left < right)
        {
            (chars[left], chars[right]) = (chars[right], chars[left]);

            left++; right--;
        }
    }
}