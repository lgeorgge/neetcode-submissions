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
    // public List<int> InorderTraversal(TreeNode root) {
        
    // }

    private void traverse(List<int> list, TreeNode currentNode)
    {
        if (currentNode is null)
            return;
        traverse(list, currentNode.left);
        list.Add(currentNode.val);
        traverse(list, currentNode.right);
    }

    public List<int> InorderTraversal(TreeNode root)
    {
        var ans = new List<int>();
        traverse(ans, root);
        return ans;
    }
}