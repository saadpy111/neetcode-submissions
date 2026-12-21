public class Solution {
    public bool IsAnagram(string s, string t)
    {
        if(s.Length != t.Length) return false;
        Dictionary<char,int> dic = new  Dictionary<char,int>();
        // add chars of s in dictionary by for loop 
         foreach(var c in s)
         {
            if(!dic.ContainsKey(c))
               dic.Add(c,1);
            else
               dic[c]++;    
         }

        // remove chars of t from same dic 
          foreach(var c in t)
          {
             if(dic.ContainsKey(c) && dic[c] > 0 )
               dic[c]--;
             else  
               return false;
          }

        // if dic is empty then return true else return false
          foreach(var pair in dic)
             if(pair.Value != 0)
                return false;

          return true;      
    }
}
