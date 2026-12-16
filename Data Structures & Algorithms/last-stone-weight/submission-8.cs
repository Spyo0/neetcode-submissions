public class Solution {
    public int LastStoneWeight(int[] stones) {
        if (stones == null || stones.Length == 0) {
            return stones[0];
        }

        var list = stones.ToList();

        while (list.Count > 1) {
            list.Sort();
            list.Reverse();
            if (list[0] == list[1]) {
                list.RemoveRange(0, 2);
            } else {
                list[0] -= list[1];
                list.RemoveAt(1);
            }
        }
        return list.Count == 1 ? list[0] : 0;
    }
}
