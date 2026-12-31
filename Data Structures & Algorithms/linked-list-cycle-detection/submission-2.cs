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
    public bool HasCycle(ListNode head) 
    {
        if(head == null || head.next == null)
          return false;
        var slowPointer = head;
        var fastPointer = head.next;
        while(true)
        {
            if(fastPointer == null || fastPointer.next == null || fastPointer.next.next == null )
               return false;
            if(fastPointer == slowPointer)
               return true;
            fastPointer = fastPointer.next.next;
            slowPointer = slowPointer.next;

        }
        return false;
    }
}
