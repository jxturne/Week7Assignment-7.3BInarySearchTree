using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mod8BSTDemo
{
    internal class Node
    {
        public int data;
        public Node left;
        public Node right;
        public Node(int data)
        {
            this.data = data;
            this.left = null;
            this.right = null;
        }
    }

    class BinarySearchTree
    {
        
        private Node root;
        public Node Root
        {
            get { return root; }
        }
        public BinarySearchTree()
        {
            this.root = null;
        }

        public void Add(int val, Node tempRoot)
        {
            Node newNode = new Node(val);
            Node temp = null;
            if (this.root != null)
            {

                while (tempRoot != null)
                {
                    temp = tempRoot;
                    if (tempRoot.data == val)
                    {
                        Console.WriteLine("Value already exists in the tree. Duplicate values are not allowed.");
                        return;
                    }
                    else if (val < tempRoot.data)
                    {
                        tempRoot = tempRoot.left;
                    }
                    else
                    {
                        tempRoot = tempRoot.right;
                    }

                }
                // we have reached the leaf node where the new node should be inserted
                // the temp points to leaf mode.
                if (val < temp.data)
                {
                    temp.left = newNode;
                }
                else
                {
                    temp.right = newNode;
                }



            }
            else
            {
                this.root = newNode;// if tree is empty, new node becomes the root
            }

        }

        public bool Search(int val)
        {
            Node temp = this.root;
            while (temp != null)
            {
                if (temp.data == val)
                {
                    return true;// value found in the tree
                }
                else if (val < temp.data)
                {
                    temp = temp.left;// move to left subtree
                }
                else
                {
                    temp = temp.right;// move to right subtree
                }
            }
            return false;// value not found in the tree

        }


        public void InOrder(Node tempRoot)
        {
            if (tempRoot != null)
            {
                InOrder(tempRoot.left);// visit left subtree
                Console.Write(tempRoot.data + " ");// visit current node
                InOrder(tempRoot.right);// visit right subtree
            }
        }
        public void PreOrder(Node tempRoot)
        {
            if (tempRoot != null)
            {
                Console.Write(tempRoot.data + " ");// visit current node
                PreOrder(tempRoot.left);// visit left subtree
                PreOrder(tempRoot.right);// visit right subtree
            }
        }
        public void PostOrder(Node tempRoot)
        {
            if (tempRoot != null)
            {
                PostOrder(tempRoot.left);// visit left subtree
                PostOrder(tempRoot.right);// visit right subtree
                Console.Write(tempRoot.data + " ");// visit current node
            }
        }
    }
}
