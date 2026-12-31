 public class Solution {
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) 
    {
        var p1 = list1;
        var p2 = list2;
        ListNode head = null;
        ListNode pre = null;
        while(p1!= null || p2 != null )
        {
             int min = (p1?.val??int.MaxValue ) <= ( p2?.val ??int.MaxValue) ? p1.val : p2.val;
             int pointerNum = (p1?.val??int.MaxValue) <= (p2?.val ??int.MaxValue) ? 1 : 2;
             var current =  new ListNode(min);
             head = (pre == null) ? current : head;  
             if (pre != null)
                pre.next = current;
             if(pointerNum == 1)   
                p1 = p1.next;  
             else
                p2 = p2.next;
           pre = current;
        } 
          return head;

    }
}