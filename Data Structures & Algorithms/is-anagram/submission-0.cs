public class Solution {
    public bool IsAnagram(string s, string t)
{
    if (s.Length != t.Length)
    {
        return false;
    }

    var charsOfS = s.AsEnumerable();
    var charsOfT = t.AsEnumerable();

    var mapS = charsOfS
        .GroupBy(x => x)
        .ToDictionary(x => x.Key, x => x.Count());
    var mapT = charsOfT
        .GroupBy(x => x)
        .ToDictionary(x => x.Key, x => x.Count());

    foreach (var key in mapS.Keys)
    {
        if (!mapT.ContainsKey(key)) 
        {
            return false;
        }

        var countT = mapT[key];
        var countS = mapS[key];

        if (countT != countS)
        {
            return false;
        }
    }

    return true;
}
}
