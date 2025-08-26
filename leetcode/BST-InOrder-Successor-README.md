# BST In-Order Successor Implementation

## Problem Description
Write a function `findInOrderSuccessor` that returns the in-order successor of a given node in a Binary Search Tree (BST).

The **in-order successor** of a node is the node that appears immediately after the given node in an in-order traversal of the BST.

## Solution Overview

### Files Created:
1. `bst-inorder-successor.cs` - Main implementation with two approaches
2. `bst-inorder-successor-tests.cs` - Comprehensive test cases
3. `BST-InOrder-Successor-README.md` - This documentation

### Algorithm Explanation

The function uses the BST property to efficiently find the successor in O(h) time where h is the height of the tree.

#### Two Main Cases:

**Case 1: InputNode has a right subtree**
- The successor is the leftmost (smallest) node in the right subtree
- This is because in in-order traversal, we visit left subtree, then node, then right subtree

**Case 2: InputNode has no right subtree**
- The successor is the lowest ancestor for which the inputNode lies in the left subtree
- We traverse from root, keeping track of potential successors

### Code Structure

```csharp
public TreeNode findInOrderSuccessor(TreeNode root, TreeNode inputNode)
```

**Parameters:**
- `root`: The root of the Binary Search Tree
- `inputNode`: The node whose successor we want to find

**Returns:**
- The in-order successor TreeNode, or null if no successor exists

### Implementation Details

#### Main Implementation (Iterative)
- **Time Complexity:** O(h) where h is height of tree
- **Space Complexity:** O(1) - uses constant extra space
- Uses iterative approach to avoid recursion overhead

#### Alternative Implementation (Recursive)
- **Time Complexity:** O(h) where h is height of tree  
- **Space Complexity:** O(h) due to recursion stack
- More concise code, similar to existing leetcode solutions in the project

### Test Cases Covered

1. **Basic case**: Node with right subtree
2. **Ancestor case**: Node without right subtree, successor is ancestor
3. **Edge case**: Rightmost node (no successor)
4. **Root case**: Finding successor of root node
5. **Single node**: Tree with only one node
6. **Complex tree**: Multiple scenarios in larger tree

### Example Usage

```csharp
//        5
//       / \
//      3   7
//     / \ / \
//    2  4 6  8

TreeNode root = new TreeNode(5);
// ... build tree ...

Solution solution = new Solution();
TreeNode successor = solution.findInOrderSuccessor(root, nodeWith3);
// Returns node with value 4
```

### In-Order Traversal Sequence
For the tree above: 2 → 3 → 4 → 5 → 6 → 7 → 8

- Successor of 2 is 3
- Successor of 3 is 4  
- Successor of 4 is 5
- Successor of 5 is 6
- Successor of 6 is 7
- Successor of 7 is 8
- Successor of 8 is null (no successor)

## Key Insights

1. **BST Property**: Left subtree values < root < right subtree values
2. **In-order gives sorted sequence**: In-order traversal of BST gives values in ascending order
3. **Two distinct cases**: With/without right subtree require different approaches
4. **Ancestor tracking**: When no right subtree, we need to find the right ancestor

This implementation provides an efficient solution that leverages the BST structure to find successors without performing a full in-order traversal.