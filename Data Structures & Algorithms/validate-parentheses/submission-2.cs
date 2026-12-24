public class Solution {
    public bool IsValid(string s) 
    {
        Stack<int> stack = new Stack<int>();

        foreach(var c in s)
        {
            if(c == '(' || c == '[' || c == '{')
              stack.Push(c);
            else
            {
                if(stack.Count ==0) return false;
                var peek = stack.Peek();
               if(c == ')' && peek == '(')
                  stack.Pop();
               else if(c == ']' && peek == '[')
                  stack.Pop();
               else if(c == '}' && peek == '{')
                  stack.Pop();   
               else
                return false;  
            }  
            
        }
        return stack.Count == 0 ? true : false;
        
    }
}
