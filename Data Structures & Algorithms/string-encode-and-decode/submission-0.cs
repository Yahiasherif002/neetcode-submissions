public class Solution
{

    public string Encode(IList<string> strs)
    {
        return String.Concat(strs.SelectMany(s => $"{s.Length}:{s}"));
    }

    public List<string> Decode(string s)
    {
        List<string> strs = new List<string>();
        int i = 0;
        while (i < s.Length)
        {
            int j = i;

            while (s[j] != ':')
            {
                j++;
            }

            int.TryParse(s.Substring(i, j - i), out var len); // get the length of the string // 4 // 6 
            j++;
            strs.Add(s.Substring(j, len)); // yahia
            i = j + len; // 2+6 = 8 
        }
        return strs;
    }
    }