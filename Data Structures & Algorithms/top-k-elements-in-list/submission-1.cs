public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> map = new Dictionary<int,int>();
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
        //make a bucket of occurences
        List<int>[] buckets = new List<int>[nums.Length + 1];
        foreach(var pair in map)
        {
            //if list does not exist here make it
            if(buckets[pair.Value] == null)
                buckets[pair.Value] = new List<int>();
            
            //add key to this list
            buckets[pair.Value].Add(pair.Key);
        }

        List<int> answerList = new List<int>();
        //loop through buckets backwards
        int count = 0;
        for(int i = buckets.Length - 1; i > 0; i--)
        {

            //no list then continue
            if(buckets[i] == null)
                continue;
            
            foreach(int num in buckets[i])
            {
                if(count == k)
                    break;
                //add answers
                answerList.Add(num);
                count++;
                //check if we have k amount of items
                
            }

            
        }

        return answerList.ToArray();

    }
}
