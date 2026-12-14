public class Solution {
    public bool IsAnagram(string s, string t) {
        //cannot be anagram if different length
        if (s.Length != t.Length)
            return false;

        //represents the alphabet
        int[] count = new int[26];

        for(int i = 0; i < s.Length; i++)
        {
            //use ASCII and will always be lowercase
            count[s[i] - 'a']++;
            count[t[i] - 'a']--;
            //eventually both letters should cancel out if all exist
            //anything only in 1 word will have 1 only
        }

        foreach (int num in count)
        {
            if (num != 0) 
                return false;
        }

        return true;

    }
}
