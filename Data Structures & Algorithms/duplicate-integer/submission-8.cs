public class Solution 
{
    public bool hasDuplicate(int[] nums) 
    {
        var distinctedNums = nums.Distinct().ToArray();

        return distinctedNums.Length != nums.Length;        
    }
}