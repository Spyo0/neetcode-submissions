public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var groups = new Dictionary<string, List<string>>();

        foreach (string word in strs) {
            var counts = new int[26];

            foreach (char letter in word) {
                counts[letter - 'a']++;
            }

            string key = string.Join(",", counts);

            if (!groups.TryGetValue(key, out var group)) {
                group = new List<string>();
                groups[key] = group;
            }

            group.Add(word);
        }

        return new List<List<string>>(groups.Values);
    }
}
