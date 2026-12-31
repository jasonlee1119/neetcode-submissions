public class Solution 
{
    public bool IsPalindrome(string s) 
    {
        var charArray = s.ToCharArray().Where(x => char.IsLetterOrDigit(x)).ToArray();
        var length = charArray.Length;

        for (var i = 0; i < length; i++)
        {
            if (char.ToLower(charArray[i]) != char.ToLower(charArray[length - i -1]))
            {
                return false;
            }
        }
        return true;
    }
}