public class Solution 
{
    public bool hasDuplicate(int[] nums) 
    {
        var distinctedNums = nums.Distinct();

        return distinctedNums.Count() != nums.Length;        
    }
}