
public class Solution {
    public void ReorderList(ListNode head) 
    {

        //split the list
        var fast = head.next;
        var slow = head;
        while( !( fast == null ||  fast.next == null ) )
        {
             slow = slow.next;
             fast = fast.next.next;
        }

        var head2 = slow.next;
        slow.next = null;
        // reverse list no.2
        
        var current = head2;
        ListNode pre = null;
        while(current != null)
        {
            var next = current.next;
            current.next = pre;
            pre = current;
            current = next;
        }
        var head1 = head;
            head2 = pre;
        ListNode last = null; 
        while(head2 != null)
        {
            var next1 = head1.next;
            var next2 = head2.next;
            head1.next = head2;
            if(last != null)
                last.next = head1;
            last = head2;
            last.next = null;
            head1 = next1;
            head2 = next2;
        }
        if(head1 != null && last != null)
            last.next = head1;
        
    }
}
