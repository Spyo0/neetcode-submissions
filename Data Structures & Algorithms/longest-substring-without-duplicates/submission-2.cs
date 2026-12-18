public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var seen = new HashSet<char>();
        int best = 0;
        int left = 0;

        foreach(char c in s){
            while(seen.Contains(c)){
                seen.Remove(s[left]);
                left++;
            }
        seen.Add(c);
        best = Math.Max(best, seen.Count);
        }
        return best;
    }
}
