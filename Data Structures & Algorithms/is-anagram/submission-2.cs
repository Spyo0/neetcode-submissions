public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }
        int[] counts = new int[26];
        foreach(char c in s){
            counts[c - 'a']++;
        }
        foreach(char c in t){
            counts[c - 'a']--;
        }

        foreach(int i in counts){
            if(i != 0){
                return false;
            }
        }
        return true;
    }
}
