/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public bool HasCycle(ListNode head) {
        //make 2 nodes to catch eachother
        ListNode tortoise = head;
        ListNode hare = head;

        while(hare != null && hare.next != null)
        {
            //move once
            tortoise = tortoise.next;
            //move twice
            hare = hare.next.next;

            if(tortoise == hare)
            {
                //they have caught eachother, cycle
                return true;
            }
        }

        return false;
    }
}
