public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var substring = new List<char>();
        int best = 0;

        foreach (char letter in s) {
            while (substring.Contains(letter)) {
                substring.RemoveAt(0);
            }

            substring.Add(letter);
            best = Math.Max(best, substring.Count);
        }

        return best;
    }
}
