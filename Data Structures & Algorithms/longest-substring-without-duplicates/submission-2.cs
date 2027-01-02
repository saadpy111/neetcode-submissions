public class Solution {
    public int LengthOfLongestSubstring(string s) 
    {
        int p1 = 0 ; 
        int p2 = 0 ; 
        var dic = new Dictionary<char , int> ();
        int max = 0;
        int count = 0;
        while(p2 < s.Length)
        {
            if(!dic.ContainsKey(s[p2]))
            {
                dic[s[p2]] = p2;
                count++;
                p2++;
            }
            else
            {
                int i = dic[s[p2]];
                int  n = i-p1 ;
        
                while(n >= 0 )
                {
                    dic.Remove(s[p1]);
                    p1++;
                    n--;
                    count--;
                }
            }
            max = count > max ? count : max; 
        }  
        return max;
    }
}
