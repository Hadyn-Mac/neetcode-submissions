public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        int[] answer = new int[temperatures.Length];
        //create a stack
        Stack<int> stack = new Stack<int>();

        for(int i = 0; i < temperatures.Length; i++)
        {
            //while we have items in the stack and something is warmer than current temp
            while(stack.Count > 0 && temperatures[i] > temperatures[stack.Peek()])
            {
                //get the index of the warmer day 
                int previousIndex = stack.Pop();

                //calculate how many days
                answer[previousIndex] = i - previousIndex;

            }

            stack.Push(i);
        }

        return answer;
    }
}
