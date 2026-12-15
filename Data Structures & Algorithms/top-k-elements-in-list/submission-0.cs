public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> map = new Dictionary<int,int>();
        List<int> answerList = new List<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            //check if exists in map
            if(map.ContainsKey(nums[i]))
            {
                //if it does increment occurence count
                map[nums[i]]++;

            }
            else
            {
                //is not in map yet, so add it with an occurence of 1
                map.Add(nums[i],1);
            }
        }
        //order the map by value and take k and insert the keys
        answerList = map.OrderByDescending(x => x.Value).Take(k).Select(x => x.Key).ToList();

        return answerList.ToArray();

    }
}
