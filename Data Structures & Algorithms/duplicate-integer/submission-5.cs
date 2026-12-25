public class Solution 
{
    public bool hasDuplicate(int[] nums) 
    {
        var distinctNums = nums.ToHashSet();

        return distinctNums.Count != nums.Length;
        // var sortedNums = nums.OrderBy(x => x).ToArray();

        // for (var i = 0; i < sortedNums.Length -1; i++)
        // {
        //     if (sortedNums[i] == sortedNums[i+1])
        //     {
        //         return true;
        //     }

        //     // continue;
        // }

        // return false;
    }
}