public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        List<List<string>> answer = new List<List<string>>();
        Dictionary<string,int> map = new Dictionary<string,int>();
        int mapCount = 0;
        for(int i = 0; i < strs.Length; i++)
        {
            //convert to char array, sort then make a string
            char[] chars = strs[i].ToCharArray();
            Array.Sort(chars);
            //now assign to string
            string sorted = new string(chars);
            if(map.ContainsKey(sorted))
            {
                //part of an existing group
                answer[map[sorted]].Add(strs[i]);
            }
            else
            {
                //we have encountered a new group
                map.Add(sorted,mapCount);
                answer.Add(new List<string>());
                answer[mapCount].Add(strs[i]);
                mapCount++;
            }

        }
        return answer;
    }
}
