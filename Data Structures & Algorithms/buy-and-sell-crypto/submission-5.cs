public class Solution {
    public int MaxProfit(int[] prices) {
        int maxP = 0;
        int l = 0,
            r = 1;

        while (r < prices.Length)
        {
            if (prices[l] < prices[r])
            {
                int p = prices[r] - prices[l];
                maxP = Math.Max(p, maxP);
            }
            else
            {
                l=r;
            }
            r++;
        }

        return maxP;
    }
}
