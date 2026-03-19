using ClassLibrary1;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
namespace Lab_12
{
    public class TreeNode 
    {

        public Transport data { get; set; }
        public TreeNode left { get; set; }
        public TreeNode right { get; set; }
       
        public TreeNode()
        {

        }
        public TreeNode(Transport d)
        {
            data = d;
            left = null;
            right = null;
        }

        public override string ToString()
        {
            return data + " ";
        }


       
       

    }

}
