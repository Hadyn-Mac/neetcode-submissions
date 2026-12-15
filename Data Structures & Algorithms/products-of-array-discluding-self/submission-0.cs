public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int[] answer = new int[nums.Length];
        //we want to collect all the products to the left of a current number
        //initialize with 1
        answer[0] = 1;
        //1st index is first number to the left
        answer[1] = nums[0];
        for(int i = 2; i < nums.Length; i++)
        {
            //initialize then multiply by the previous number 
            answer[i] = answer[i - 1] * nums[i - 1];
        }

        //now we have to do the same process going from the right and collect all the products and apply
        int rightProduct = 1;
        for(int i = nums.Length - 1; i >= 0; i--)
        {
            answer[i] *= rightProduct;
            rightProduct *= nums[i];
        }   

        return answer;
    }
}
