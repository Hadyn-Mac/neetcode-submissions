public class Solution {
    public bool IsAnagram(string s, string t) {
        string sortS = new string(s.Order().ToArray());
        string sortT = new string(t.Order().ToArray());

        return string.Equals(sortS, sortT, StringComparison.OrdinalIgnoreCase);
    }
}
