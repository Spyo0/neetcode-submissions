public class Solution {
    public int LastStoneWeight(int[] stones) {
        int n = stones.Length;
        if(stones.Length == 1){
            return stones[0];
        }
        while (true) {
            Array.Sort(stones);
            Array.Reverse(stones);
            if (stones[1] == 0) {
                return stones[0];
            }
            if (stones[0] == stones[1]) {
                stones[0] = 0;
                stones[1] = 0;
            } else {
                stones[0] -= stones[1];
                stones[1] = 0;
            }
        }
    }
}
