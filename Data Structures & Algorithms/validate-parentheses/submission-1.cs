public class Solution {
    public bool IsValid(string s) {
        Stack<char> stack = new Stack<char>();

        for(int i = 0; i < s.Length; i++)
        {
             char c = s[i];

            // Opening brackets
            if(c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
            }
            else
            {
                //see if there is something to compare
                if(stack.Count == 0)
                {
                    //got a closing for no reason
                    return false;
                }
                else
                {
                    //see if the top of stack and current item make a valid close
                    char top = stack.Peek();
                    string combo = top + "" + c;
                    if(combo == "()" || combo == "[]" || combo == "{}")
                    {
                        //remove from stack
                        stack.Pop();
                    }
                    else
                    {
                        //invalid close
                        return false;
                    }
                }
            }
        }
        if(stack.Count() != 0)
        {
            //we did not close everything
            return false;
        }
        //was valid
        return true;
        
    }
}
