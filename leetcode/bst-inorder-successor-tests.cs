using System;

// Test cases for BST In-Order Successor implementation
public class TreeNode {
    public int val;
    public TreeNode left;
    public TreeNode right;
    public TreeNode(int x) { val = x; }
}

public class BSTInOrderSuccessorTests {
    public static void Main(string[] args) {
        RunAllTests();
    }
    
    public static void RunAllTests() {
        Console.WriteLine("Running BST In-Order Successor Tests...\n");
        
        // Test 1: Basic case with successor in right subtree
        TestCase1();
        
        // Test 2: Successor is ancestor (no right subtree)
        TestCase2();
        
        // Test 3: No successor (rightmost node)
        TestCase3();
        
        // Test 4: Root node with successor
        TestCase4();
        
        // Test 5: Single node tree
        TestCase5();
        
        // Test 6: Complex tree
        TestCase6();
        
        Console.WriteLine("\nAll tests completed!");
    }
    
    // Test Case 1: Node has right subtree
    //        5
    //       / \
    //      3   7
    //     / \ / \
    //    2  4 6  8
    // findInOrderSuccessor(root, node(3)) should return node(4)
    static void TestCase1() {
        Console.WriteLine("Test Case 1: Node has right subtree");
        TreeNode root = new TreeNode(5);
        root.left = new TreeNode(3);
        root.right = new TreeNode(7);
        root.left.left = new TreeNode(2);
        root.left.right = new TreeNode(4);
        root.right.left = new TreeNode(6);
        root.right.right = new TreeNode(8);
        
        Solution solution = new Solution();
        TreeNode result = solution.findInOrderSuccessor(root, root.left); // node(3)
        
        Console.WriteLine($"Input: node(3), Expected: 4, Got: {(result?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 1: {(result?.val == 4 ? "PASSED" : "FAILED")}\n");
    }
    
    // Test Case 2: Node has no right subtree, successor is ancestor
    //        5
    //       / \
    //      3   7
    //     / \ 
    //    2  4
    // findInOrderSuccessor(root, node(4)) should return node(5)
    static void TestCase2() {
        Console.WriteLine("Test Case 2: Successor is ancestor");
        TreeNode root = new TreeNode(5);
        root.left = new TreeNode(3);
        root.right = new TreeNode(7);
        root.left.left = new TreeNode(2);
        root.left.right = new TreeNode(4);
        
        Solution solution = new Solution();
        TreeNode result = solution.findInOrderSuccessor(root, root.left.right); // node(4)
        
        Console.WriteLine($"Input: node(4), Expected: 5, Got: {(result?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 2: {(result?.val == 5 ? "PASSED" : "FAILED")}\n");
    }
    
    // Test Case 3: Rightmost node (no successor)
    //        5
    //       / \
    //      3   7
    //     / \ / \
    //    2  4 6  8
    // findInOrderSuccessor(root, node(8)) should return null
    static void TestCase3() {
        Console.WriteLine("Test Case 3: No successor (rightmost node)");
        TreeNode root = new TreeNode(5);
        root.left = new TreeNode(3);
        root.right = new TreeNode(7);
        root.left.left = new TreeNode(2);
        root.left.right = new TreeNode(4);
        root.right.left = new TreeNode(6);
        root.right.right = new TreeNode(8);
        
        Solution solution = new Solution();
        TreeNode result = solution.findInOrderSuccessor(root, root.right.right); // node(8)
        
        Console.WriteLine($"Input: node(8), Expected: null, Got: {(result?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 3: {(result == null ? "PASSED" : "FAILED")}\n");
    }
    
    // Test Case 4: Root node successor
    //        5
    //       / \
    //      3   7
    // findInOrderSuccessor(root, node(5)) should return node(7)
    static void TestCase4() {
        Console.WriteLine("Test Case 4: Root node successor");
        TreeNode root = new TreeNode(5);
        root.left = new TreeNode(3);
        root.right = new TreeNode(7);
        
        Solution solution = new Solution();
        TreeNode result = solution.findInOrderSuccessor(root, root); // node(5)
        
        Console.WriteLine($"Input: node(5), Expected: 7, Got: {(result?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 4: {(result?.val == 7 ? "PASSED" : "FAILED")}\n");
    }
    
    // Test Case 5: Single node (no successor)
    static void TestCase5() {
        Console.WriteLine("Test Case 5: Single node tree");
        TreeNode root = new TreeNode(5);
        
        Solution solution = new Solution();
        TreeNode result = solution.findInOrderSuccessor(root, root);
        
        Console.WriteLine($"Input: node(5), Expected: null, Got: {(result?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 5: {(result == null ? "PASSED" : "FAILED")}\n");
    }
    
    // Test Case 6: Complex tree - various scenarios
    //           10
    //         /    \
    //        5      15
    //       / \    /  \
    //      3   7  12  18
    //     /   / \   \
    //    1   6   8  13
    static void TestCase6() {
        Console.WriteLine("Test Case 6: Complex tree scenarios");
        TreeNode root = new TreeNode(10);
        root.left = new TreeNode(5);
        root.right = new TreeNode(15);
        root.left.left = new TreeNode(3);
        root.left.right = new TreeNode(7);
        root.right.left = new TreeNode(12);
        root.right.right = new TreeNode(18);
        root.left.left.left = new TreeNode(1);
        root.left.right.left = new TreeNode(6);
        root.left.right.right = new TreeNode(8);
        root.right.left.right = new TreeNode(13);
        
        Solution solution = new Solution();
        
        // Test 6a: node(1) -> successor should be node(3)
        TreeNode result6a = solution.findInOrderSuccessor(root, root.left.left.left); // node(1)
        Console.WriteLine($"Input: node(1), Expected: 3, Got: {(result6a?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 6a: {(result6a?.val == 3 ? "PASSED" : "FAILED")}");
        
        // Test 6b: node(6) -> successor should be node(7)
        TreeNode result6b = solution.findInOrderSuccessor(root, root.left.right.left); // node(6)
        Console.WriteLine($"Input: node(6), Expected: 7, Got: {(result6b?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 6b: {(result6b?.val == 7 ? "PASSED" : "FAILED")}");
        
        // Test 6c: node(8) -> successor should be node(10)
        TreeNode result6c = solution.findInOrderSuccessor(root, root.left.right.right); // node(8)
        Console.WriteLine($"Input: node(8), Expected: 10, Got: {(result6c?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 6c: {(result6c?.val == 10 ? "PASSED" : "FAILED")}");
        
        // Test 6d: node(13) -> successor should be node(15)
        TreeNode result6d = solution.findInOrderSuccessor(root, root.right.left.right); // node(13)
        Console.WriteLine($"Input: node(13), Expected: 15, Got: {(result6d?.val.ToString() ?? "null")}");
        Console.WriteLine($"Test 6d: {(result6d?.val == 15 ? "PASSED" : "FAILED")}\n");
    }
}