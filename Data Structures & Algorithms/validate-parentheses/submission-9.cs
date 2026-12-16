public class Solution {
    public bool IsValid(string s) {
        if(s.Length <= 1){
            return false;
        }
        var stack = new Stack<char>();
        foreach(char p in s){
            if(
                p == '(' ||
                p == '{' ||
                p == '['
            ){
                stack.Push(p);
            } else if(
                p == ')'
            ){
                if(stack.Count == 0 || stack.Peek() != '('){
                    return false;
                } stack.Pop();
                
            } else if(
                p == '}'
            ){
                if(stack.Count == 0 || stack.Peek() != '{'){
                    return false;
                } stack.Pop();
                
            } else if(
                p == ']'
            ){
                if(stack.Count == 0 || stack.Peek() != '['){
                    return false;
                } stack.Pop();
                
            }

        }
        if(stack.Count == 0){
            return true;
        }
        return false;
    }
}
