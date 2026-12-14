public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> map = new Dictionary<int, int>();
        int[] answer = new int[2];
        for(int i = 0; i < nums.Length; i++)
        {
            //the other part of the number that gets us target
            int complement = target - nums[i];

            //if the complement is in the map we have found our answer
            if(map.ContainsKey(complement))
            {
                answer[0]=map[complement];
                answer[1]=i;
                return answer;
            }
            else
                map.TryAdd(nums[i],i);
        }
        return new int[2];
    }
}
