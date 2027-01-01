public class Solution {
    public ListNode RemoveNthFromEnd(ListNode head, int n) 
    {
        int length = LinkedListLength(head);
        int  k = length - n;
        int i = 0;
        var current = head;
        ListNode pre = null;
        while(i < k)
        {
            pre = current;
            current = current.next;
            i++;
        }
        if(pre == null)
         head = head.next;
        else
        {
               var next = current.next;
               pre.next = next; 
        } 
        return head;
    }
    public int LinkedListLength(ListNode head)
    {
         var p1 = head;
         int l = 0;
         while(p1 != null)
         {
              p1 = p1.next;
              l++;
         }
         return l;
    }
}
