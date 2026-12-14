public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> map = new Dictionary<int, int>();
        for(int i = 0; i < nums.Length; i++)
        {
            //the other part of the number that gets us target
            int complement = target - nums[i];

            //if the complement is in the map we have found our answer
            if(map.TryGetValue(complement, out int index))
            {
                return new int[] {index,i};
            }
            else
                map.TryAdd(nums[i],i);
        }
        return new int[2];
    }
}
