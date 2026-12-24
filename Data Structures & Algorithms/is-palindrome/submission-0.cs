public class Solution {
    public bool IsPalindrome(string s) 
    {
        int i = 0 ; 
        int j = s.Length-1;
        while(i < j)
        {
            var p1  = char.ToLower(s[i]);
            var p2  = char.ToLower(s[j]);

            if(char.IsLetterOrDigit(p1) && char.IsLetterOrDigit(p2))
            {
               if(p1 == p2)
                {
                    i++;
                    j--;
                } 
                else
                  return false;

            }

            else if(!char.IsLetterOrDigit(p1))
               i++;
            else
               j--;   
        }
        return true;
    }
}
