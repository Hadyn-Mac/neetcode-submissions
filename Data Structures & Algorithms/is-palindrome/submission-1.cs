public class Solution {
    public bool IsPalindrome(string s) {
        //convert to char array
        char[] sArray = s.ToCharArray();

        int left = 0;
        int right = s.Length - 1;
        //move the pointers until they meet
        while(left < right)
        {
           // Skip invalid characters on the left
            if(!char.IsLetterOrDigit(s[left]))
            {
                left++;
                continue;
            }

            // Skip invalid characters on the right
            if(!char.IsLetterOrDigit(s[right]))
            {
                right--;
                continue;
            }
            
            //can now compare
            if(char.ToUpperInvariant(s[left]) != char.ToUpperInvariant(s[right]))
                return false;
            else
            {
                //need to move pointers
                left++;
                right--;
            }
        }

        return true;

    }
}
