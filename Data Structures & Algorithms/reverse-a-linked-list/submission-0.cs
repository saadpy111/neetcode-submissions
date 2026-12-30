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
    public ListNode ReverseList(ListNode head) 
    {
        if(head == null) return head;
        var stack = new Stack<int>();
        var tempHead = head;
        while(tempHead != null) 
        {
            stack.Push(tempHead.val);
            tempHead = tempHead.next;
        }
        
         head = new ListNode(stack.Pop());
         int count = stack.Count();
         tempHead = head;      
        while(count > 0) 
        {
            tempHead.next = new ListNode(stack.Pop());
            tempHead = tempHead.next;
            count--;
        }
        return head;
    }
}
