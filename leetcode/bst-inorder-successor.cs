//BST In-Order Successor Search
//Function to find the in-order successor of a given node in a Binary Search Tree

/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int x) { val = x; }
 * }
 */
public class Solution {
    /// <summary>
    /// Finds the in-order successor of the given inputNode in a Binary Search Tree.
    /// The in-order successor is the node that comes immediately after the inputNode
    /// in an in-order traversal of the BST.
    /// 
    /// Algorithm:
    /// 1. If inputNode has a right subtree, successor is the leftmost node in right subtree
    /// 2. If no right subtree, find the lowest ancestor where inputNode is in left subtree
    /// 
    /// Time Complexity: O(h) where h is height of tree
    /// Space Complexity: O(1)
    /// </summary>
    /// <param name="root">The root of the Binary Search Tree</param>
    /// <param name="inputNode">The node whose successor we want to find</param>
    /// <returns>The in-order successor TreeNode, or null if no successor exists</returns>
    public TreeNode findInOrderSuccessor(TreeNode root, TreeNode inputNode) {
        if (root == null || inputNode == null) return null;
        
        // Case 1: If inputNode has a right subtree, successor is the leftmost node in right subtree
        if (inputNode.right != null) {
            return FindLeftmost(inputNode.right);
        }
        
        // Case 2: If no right subtree, we need to find the ancestor node where inputNode 
        // would be in the left subtree
        TreeNode successor = null;
        TreeNode current = root;
        
        while (current != null) {
            if (inputNode.val < current.val) {
                // inputNode is in left subtree, current could be successor
                successor = current;
                current = current.left;
            } else if (inputNode.val > current.val) {
                // inputNode is in right subtree
                current = current.right;
            } else {
                // Found the inputNode, break
                break;
            }
        }
        
        return successor;
    }
    
    /// <summary>
    /// Helper method to find the leftmost (smallest) node in a subtree
    /// </summary>
    /// <param name="node">Root of the subtree</param>
    /// <returns>The leftmost TreeNode</returns>
    private TreeNode FindLeftmost(TreeNode node) {
        while (node.left != null) {
            node = node.left;
        }
        return node;
    }
}

// Alternative recursive implementation (similar to existing leetcode solutions)
public class SolutionRecursive {
    /// <summary>
    /// Recursive implementation of in-order successor finding
    /// </summary>
    /// <param name="root">The root of the Binary Search Tree</param>
    /// <param name="inputNode">The node whose successor we want to find</param>
    /// <returns>The in-order successor TreeNode, or null if no successor exists</returns>
    public TreeNode findInOrderSuccessor(TreeNode root, TreeNode inputNode) {
        if (root == null || inputNode == null) return null;
        
        // If root value is less than or equal to inputNode value,
        // successor must be in right subtree
        if (root.val <= inputNode.val) {
            return findInOrderSuccessor(root.right, inputNode);
        }
        
        // If root value is greater than inputNode value,
        // root could be successor, but check left subtree first
        TreeNode leftSuccessor = findInOrderSuccessor(root.left, inputNode);
        return leftSuccessor != null ? leftSuccessor : root;
    }
}