public class Solution
{
    public void IsValidString(int[] map, ref int left, int right, ref int count, string s, ref int minStart, ref int minLen)
    {
        while (count == 0)
        {
            if (right - left + 1 < minLen)
            {
                minLen = right - left + 1;
                minStart = left;
            }

            map[s[left]]++;
            if (map[s[left]] > 0)
            {
                count++;
            }
            left++;
        }
    }

    public string MinWindow(string s, string t)
    {
        int[] map = new int[128];
        int left = 0;
        int minStart = 0;
        int minLen = int.MaxValue;

        foreach (char ch in t)
        {
            map[ch]++;
        }

        int currCount = t.Length;

        for (int j = 0; j < s.Length; j++)
        {
            if (map[s[j]] > 0)
            {
                currCount--;
            }
            map[s[j]]--;

            IsValidString(map, ref left, j, ref currCount, s, ref minStart, ref minLen);
        }

        return minLen == int.MaxValue ? "" : s.Substring(minStart, minLen);
    }
}
