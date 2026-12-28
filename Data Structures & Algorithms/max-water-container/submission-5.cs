public class Solution {
    public int MaxArea(int[] heights) 
    {
        int length = heights.Length;
        int i = 0;
        int j = length-1;
        int maxArea = 0;

        while( i  <  j)
        {
            
            int h1 = heights[i];
            int h2 = heights[j];
            int meanHeight = h1 <=h2 ? h1 :h2 ; 
            int area  = (j-i) * meanHeight; 
            maxArea = area > maxArea ? area : maxArea ;
            if(h1 <= h2)
              i++;
            else
             j--;
        }
        return maxArea;
    }
    
}
