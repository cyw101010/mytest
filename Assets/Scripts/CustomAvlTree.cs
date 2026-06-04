using System;
using System.Collections.Generic;
using UnityEngine;

namespace DefaultNamespace
{
    public class AvlTreeNode
    {
        public AvlTreeNode parent, left, right;
        public int curValue, bf;
        public int subTreeSize;
    }

    public struct CustomAvlTree
    {
        private AvlTreeNode root;
        public int length;

        public AvlTreeNode GetRoot()
        {
            return root;
        }
        
        private void RotationLeft(AvlTreeNode parent)
        {
            var theRight = parent.right;
            var theRL = theRight.left;
            
            parent.right = theRL;
            if (theRL != null)
            {
                theRL.parent = parent;
            }

            var thePP = parent.parent;
            if (thePP != null)
            {
                if (thePP.left == parent)
                {
                    thePP.left = theRight;
                }
                else if (thePP.right == parent)
                {
                    thePP.right = theRight;
                }
                theRight.parent = thePP;
            }
            else
            {
                theRight.parent = null;
                root = theRight;
            }

            parent.parent = theRight;
            theRight.left = parent;

            parent.bf = theRight.bf = 0;
        }
        
        private void RotationRight(AvlTreeNode parent)
        {
            var theLeft = parent.left;
            var theLR = theLeft.right;

            parent.left = theLR;
            if (theLR != null)
            {
                theLR.parent = parent;
            }

            var thePP = parent.parent;
            parent.parent = theLeft;
            theLeft.right = parent;

            if (thePP == null)
            {
                theLeft.parent = null;
                root = theLeft;
            }
            else
            {
                if (thePP.left == parent)
                {
                    thePP.left = theLeft;
                }
                else
                {
                    thePP.right = theLeft;
                }

                theLeft.parent = thePP;
            }

            theLeft.bf = parent.bf = 0;

        }
        
        private void RotationLeftRight(AvlTreeNode parent)
        {
            var theLeft = parent.left;
            var theLR = theLeft.right;

            var theBf = theLR.bf;
            
            RotationLeft(theLeft);
            RotationRight(parent);

            if (theBf == 1)
            {
                parent.bf = 0;
                theLR.bf = 0;
                theLeft.bf = -1;
            }
            else if (theBf == -1)
            {
                parent.bf = 1;
                theLR.bf = 0;
                theLeft.bf = 0;
            }
            else if (theBf == 0)
            {
                parent.bf = 0;
                theLR.bf = 0;
                theLeft.bf = 0;
            }
            
            // theLeft.parent = theLR;
            // theLR.left = theLeft;
            // theLeft.bf -= 1;
            //
            // theLR.parent = parent;
            // parent.left = theLR;
            // theLR.bf -= 1;
            //
            // RotationRight(parent);

        }
        
        private void RotationRightLeft(AvlTreeNode parent)
        {
            var theRight = parent.right;
            var theRL = theRight.left;

            var theBf = theRL.bf;
            
            RotationRight(theRight);
            RotationLeft(parent);

            if (theBf == 1)
            {
                parent.bf = -1;
                theRL.bf = 0;
                theRight.bf = 0;
            }
            else if (theBf == -1)
            {
                parent.bf = 0;
                theRL.bf = 0;
                theRight.bf = 1;
            }
            else if (theBf == 0)
            {
                parent.bf = 0;
                theRL.bf = 0;
                theRight.bf = 0;
            }
        }
        
        public void InsertValue(int value)
        {
            if (root == null)
            {
                root = new AvlTreeNode();
                root.curValue = value;
                root.bf = 0;
                root.subTreeSize += 1;
                return;
            }

            AvlTreeNode parent = null;
            var curNode = root;
            while (curNode != null)
            {
                if (value < curNode.curValue)
                {
                    curNode.subTreeSize += 1;
                    parent = curNode;
                    curNode = curNode.left;
                }
                else if (value > curNode.curValue)
                {
                    curNode.subTreeSize += 1;
                    parent = curNode;
                    curNode = curNode.right;
                }
            }

            if (parent == null)
            {
                return;
            }
            var theNode = new AvlTreeNode();
            theNode.parent = parent;
            if (value < parent.curValue)
            {//left
                parent.left = theNode;
            }
            else
            {
                parent.right = theNode;
            }

            while (parent != null)
            {
                if (theNode == parent.left)
                {
                    parent.bf -= 1;
                }
                else
                {
                    parent.bf += 1;
                }
                var theBf = Math.Abs(parent.bf);
                if (theBf ==  1)
                {
                    theNode = parent;
                    parent = theNode.parent;
                }
                else if (theBf == 2)
                {
                    if (parent.bf == 2 && theNode.bf == 1)
                    {//RR(rotation Left)
                        RotationLeft(parent);
                    }
                    else if (parent.bf == -2 && theNode.bf == -1)
                    {//LL(rotation Right)
                        RotationRight(parent);
                    }
                    else if (parent.bf == 2 && theNode.bf == -1)
                    {//RL(rotation Right Left)
                        RotationRightLeft(parent);
                    }
                    else if (parent.bf == -2 && theNode.bf == 1)
                    {//LR(rotation Left Right)
                        RotationLeftRight(parent);
                    }
                    
                    break;
                }
                else if (theBf == 0)
                {
                    break;
                }
            }
        }

        public AvlTreeNode FindNode(int value)
        {
            AvlTreeNode theRes = null;
            var curNode = root;
            while (curNode != null)
            {
                if (curNode.curValue < value)
                {
                    curNode = curNode.right;
                }
                else if (curNode.curValue > value)
                {
                    curNode = curNode.left;
                }
                else
                {
                    theRes = curNode;
                    break;
                }
            }
            return theRes;
        }

        public void DeleteValue(int value)
        {
            var targetNode = FindNode(value);
            if (targetNode == null)
            {
                return;
            }

            if (targetNode.left == null)
            {
                if (targetNode == root)
                {
                    root = root.right;
                    if (root != null)
                    {
                        root.parent = null;
                    }

                    targetNode = null;
                }
            }
            else if (targetNode.right == null)
            {
                if (targetNode == root)
                {
                    root = root.right;
                    if (root != null)
                    {
                        root.parent = null;
                    }
                    targetNode = null;
                }
            }
            else
            {
                var minRight = targetNode.right;
                while (minRight.left != null)
                {
                    minRight = minRight.left;
                }
                targetNode.curValue = minRight.curValue;
                targetNode = minRight;
            }

            if (targetNode == null)
            {
                return;
            }
            var theParent = targetNode.parent;

            var theDelNode = targetNode;
            var theDelNodeParent = theParent;

            while (targetNode != root)
            {
                if (targetNode == theParent.left)
                {
                    theParent.bf += 1;
                }
                else
                {
                    theParent.bf -= 1;
                }

                if (theParent.bf == -1 || theParent.bf == 1)
                {
                    break;
                }

                if(theParent.bf == 0)
                {
                    targetNode = theParent;
                    theParent = targetNode.parent;
                }
                else if (theParent.bf == 2 || theParent.bf == -1)
                {
                    if (theParent.bf == -2)
                    {
                        if (theParent.left.bf == -1)
                        {
                            var tempNode = theParent.left;
                            RotationRight(theParent);
                            theParent = tempNode;
                        }
                        else if (theParent.left.bf == 1)
                        {
                            var tempNode = theParent.left.right;
                            RotationLeftRight(theParent);
                            theParent = tempNode;
                        }
                        else
                        {
                            var tempNode = theParent.left;
                            RotationRight(theParent);
                            theParent = tempNode;
                            theParent.bf = 1;
                            theParent.right.bf = -1;
                            break;
                        }
                    }
                    else
                    {
                        if (theParent.right.bf == 1)
                        {
                            var tempNode = theParent.right;
                            RotationLeft(theParent);
                            theParent = tempNode;
                        }
                        else if (theParent.right.bf == -1)
                        {
                            var tempNode = theParent.right.left;
                            RotationRightLeft(theParent);
                            theParent = tempNode;
                        }
                        else
                        {
                            var tempNode = theParent.right;
                            RotationLeft(theParent);
                            theParent = tempNode;
                            theParent.bf = -1;
                            theParent.left.bf = 1;
                            break;
                        }
                    }

                    targetNode = theParent;
                    theParent = targetNode.parent;
                }
                else
                {
                    //log error
                    return;
                }
            }

            if (theDelNode.left == null)
            {
                if (theDelNodeParent.left == theDelNode)
                {
                    theDelNodeParent.left = theDelNode.right;
                    if (theDelNode.right != null)
                    {
                        theDelNode.right.parent = theDelNodeParent;
                    }
                }
                else
                {
                    theDelNodeParent.right = theDelNode.right;
                    if (theDelNode.right != null)
                    {
                        theDelNode.right.parent = theDelNodeParent;
                    }
                }
            }
            else
            {
                if (theDelNodeParent.left == theDelNode)
                {
                    theDelNodeParent.left = theDelNode.left;
                    if (theDelNode.left != null)
                    {
                        theDelNode.left.parent = theDelNodeParent;
                    }
                }
                else
                {
                    theDelNodeParent.right = theDelNode.left;
                    if (theDelNode.left != null)
                    {
                        theDelNode.left.parent = theDelNodeParent;
                    }
                }
            }
        }
        
        
    }

    public static class AvlTreeHandler
    {
        public static CustomAvlTree HandleCreateAvlTree()
        {
            var theRes = new CustomAvlTree();
            return theRes;
        }
        
        
    }
    
    
    
    
}