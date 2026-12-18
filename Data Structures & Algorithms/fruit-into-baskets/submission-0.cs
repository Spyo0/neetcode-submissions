public class Solution {
    public int TotalFruit(int[] fruits) {
        var freqFruits = new Dictionary<int, int>();
        int best = 0;
        int left = 0;

        for (int right = 0; right < fruits.Length; right++) {
            int fruit = fruits[right];
            freqFruits.TryGetValue(fruit, out int count);
            freqFruits[fruit] = count + 1;

            while (freqFruits.Count > 2) {
                int fruitToRemove = fruits[left];
                freqFruits[fruitToRemove]--;

                if (freqFruits[fruitToRemove] == 0) {
                    freqFruits.Remove(fruitToRemove);
                }

                left++;
            }

            best = Math.Max(best, right - left + 1);
        }

        return best;
    }
}