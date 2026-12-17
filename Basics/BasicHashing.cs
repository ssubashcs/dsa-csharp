internal static class BasicHashing
{
    internal static void Execute()
    {
        Console.WriteLine(HighestFreqElement_Better([10, 9 ,7]));
    }

    /// <summary> Highest Occurring Element in an Array <br/>
    /// Approach: For each element, traverse the entire array to count its occurrences and track the element with the highest frequency. </summary>
    /// <remarks> Pattern: Frequency counting <br/>
    /// Time: <c>O(n²)</c> | Space: O(1) </remarks>
    private static int HighestFreqElement_Brute(int[] nums)
    {
        int n = nums.Length;

        int maxElement = -1, maxFreq = 0;    

        for (int i = 0; i < n; i++)
        {
            int count = 0;

            for (int j = 0; j < n; j++)
            {
                if (nums[i] == nums[j]) count++;
            }

            if (count > maxFreq || count == maxFreq && nums[i] < maxElement)
            {
                maxFreq = count;
                maxElement = nums[i];
            }
        }

        return maxElement;
    }

    /// <summary> Approach: Sort the array and traverse consecutive groups of equal elements to calculate their frequencies. </summary>
    /// <remarks> Pattern: Frequency counting <br/>
    /// Time: <c>O(n log n)</c> | Space: O(1) </remarks>
    private static int HighestFreqElement_Better(int[] nums)
    {
        int n = nums.Length;

        Array.Sort(nums);

        int maxElement = nums[0], maxFreq = 1;
        int start = 0;

        while (start < n)
        {
            int end = start;

            while (end < n && nums[end] == nums[start])
            {
                end++;
            }

            int currFreq = end - start;

            if (currFreq > maxFreq)
            {
                maxFreq = currFreq;
                maxElement = nums[start];
            }

            start = end;
        }

        return maxElement;
    }

    /// <summary> Approach: Finding the element with the highest frequency using a dictionary to track element counts. </summary>
    /// <remarks> Pattern: Frequency counting <br/>
    /// Time: <c>O(n)</c> | Space: <c>O(n)</c> </remarks>
    private static int HighestFreqElement_Optimal(int[] nums)
    {
        Dictionary<int, int> hashDict = new();

        int maxElement = nums[0], maxFreq = 1;

        foreach (int num in nums)
        {
            int freq = hashDict[num] = hashDict.GetValueOrDefault(num) + 1;

            if (freq > maxFreq || freq == maxFreq && num < maxElement)
            {
                maxFreq = freq;
                maxElement = num;
            }
        }

        return maxElement;
    }
}