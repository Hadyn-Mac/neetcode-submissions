public class Solution {
    public int LongestConsecutive(int[] nums) {
        
        //create a hashset with nums
        HashSet<int> numSet = new HashSet<int>(nums);

        
        int highestCount = 0;
        
        foreach(int num in nums)
        {
            int currentNum = num;
            int count = 1;
            //first check to see if number before it does not exist in the set
            //means we have found a possible start of a sequence
            if(!numSet.Contains(num - 1))
            {
                while(numSet.Contains(currentNum + 1))
                {
                    //if exists then count up
                    count++;
                    currentNum++;
                }
                //end of sequence
            }

                //compare the 2
                highestCount = Math.Max(highestCount,count);
        }
        return highestCount;
    }
}
