public class Solution 
{
    public bool hasDuplicate(int[] nums) 
    {
        var sortedNums = nums.OrderBy(x => x).ToList();

        for (var i = 0; i < sortedNums.Count -1; i++)
        {
            if (sortedNums[i] == sortedNums[i+1])
            {
                return true;
            }

            continue;
        }

        return false;
    }
}