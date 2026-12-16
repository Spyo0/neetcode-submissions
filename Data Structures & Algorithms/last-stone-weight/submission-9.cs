public class Solution {
    public int LastStoneWeight(int[] stones) {
        if(stones == null || stones.Length == 0){
            return 0;
        }
        var list = new PriorityQueue<int, int>();
        foreach(int s in stones){
            list.Enqueue(s, -s);
        }
        while(list.Count > 1){
            int y = list.Dequeue();
            int x = list.Dequeue();
            if(y != x){
                list.Enqueue(y - x, - (y - x));
            }
        }
        return list.Count == 1 ? list.Dequeue() : 0;
    }
}
