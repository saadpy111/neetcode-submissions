public class Solution {
    public int MaxProfit(int[] prices) 
    {
        int i = 0;
        int j = 1;
        int n = prices.Length;
        int maxProfit = 0;
        if(n< 2 ) return 0;
        while(j < n)
        {
            if(prices[i] > prices[j])
                 i = j++;
            else
            { 
                int profit = prices[j] - prices[i] ;
                maxProfit = Math.Max(maxProfit , profit);
                j++;
            }     
        }
        return maxProfit;
    }
}
