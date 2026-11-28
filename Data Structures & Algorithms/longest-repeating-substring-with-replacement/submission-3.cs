public class Solution {
    public int CharacterReplacement(string s, int k) {
           int left = 0;
        int maxCount = 0;
        Dictionary<char, int> count = [];

        for (int right = 0; right < s.Length; right++)
        {
            char c = s[right];
            if (!count.ContainsKey(c))
            {
                count[c] = 0;
            }
            count[c]++;
            maxCount = Math.Max(maxCount, count[c]);

            while (right - left + 1 - maxCount > k)
            {
                count[s[left]]--;
                left++;
            }
        }

        return s.Length - left;
    }
}
