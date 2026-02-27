using Mod8BSTDemo;

namespace Week7Assignment_7._3BInarySearchTree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            BinarySearchTree bst = new BinarySearchTree();
            bst.Add(10, bst.Root);
            bst.Add(5, bst.Root);
            bst.Add(15, bst.Root);
            bst.Add(20, bst.Root);
            bst.Add(30, bst.Root);

            Node? result = SearchBST(bst.Root, 15);
            if (result != null)
            {
                Console.WriteLine($"Target Value {result.data} found in the tree.");
            }
            else
            {
                Console.WriteLine(" Target Value not found in the tree.");
            }
        }
        static Node? SearchBST(Node root, int target)
        {
            while (root != null)
            {
                if (root.data == target)
                {
                    return root;
                }
                else if (target < root.data)
                {
                    root = root.left;
                }
                else
                {
                    root = root.right;
                }
            }
                return null;
        }
    }
}
