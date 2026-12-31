public class Solution 
{
    public bool IsPalindrome(string s) 
    {
        var charArray = s.ToCharArray().Where(x => char.IsLetterOrDigit(x)).ToArray();
        var reversedCharArray = charArray.Reverse().ToArray();

        for (var i = 0; i < charArray.Length; i++)
        {
            if (char.ToLower(charArray[i]) != char.ToLower(reversedCharArray[i]))
            {
                return false;
            }
        }

        return true;
    }
}
