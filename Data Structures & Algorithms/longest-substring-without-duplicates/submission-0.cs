public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var current = new List<char>();
        int maxlength = 0;
        foreach(char letter in s){
            while(current.Contains(letter)){
                current.RemoveAt(0);
            }
            current.Add(letter);
            if(current.Count > maxlength){
                maxlength = current.Count;
            }
        }
    return maxlength;
    }
}