public class Solution 
{
    public bool IsPalindrome(string s) 
    {
        var charArray = s.ToCharArray()
            .Where(x => char.IsLetterOrDigit(x))
            .Select(x => x.ToString())
            .ToArray();
        var length = charArray.Length;

        for (var i = 0; i < length; i++)
        {
            if (!charArray[i].Equals(charArray[length - i -1], StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }
        return true;
    }
}