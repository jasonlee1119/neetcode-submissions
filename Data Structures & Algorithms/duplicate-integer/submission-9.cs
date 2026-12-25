public class Solution 
{
    public bool hasDuplicate(int[] nums) 
    {
        var distinctedNums = nums.ToHashSet();

        return distinctedNums.Count != nums.Length;        
    }
}