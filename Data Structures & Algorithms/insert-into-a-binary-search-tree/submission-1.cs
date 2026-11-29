/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    public TreeNode InsertIntoBST(TreeNode root, int val) {
        if (root is null)
        {
            root = new(val);
            return root;
        }

        var current = root;
        var prev = new TreeNode();

        while (current != null)
        {
            if (val > current.val)
            {
                prev = current;
                current = current.right;
            }
            else
            {
                prev = current;
                current = current.left;
            }
        }
        current = new(val);
        if (prev.val < current.val)
            prev.right = current;
        else
            prev.left = current;

        return root;
    
    }
}