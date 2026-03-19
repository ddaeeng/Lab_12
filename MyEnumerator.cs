using ClassLibrary1;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;


namespace Lab_12
{
    public class MyEnumerator : IEnumerator<TreeNode>

    {

        TreeNode begin;
        public TreeNode Current 
        {
            get;
            set; 
        }

        public TreeNode transports;
       
        public MyEnumerator(TreeNode c)
        {

            begin = c;
            Current = null;
        }
       

        public MyEnumerator(Collection<TreeNode> source)
        {

            begin = null;
            Current = source.treeNodes[0];
            transports = source.transports;
        }
     
        object IEnumerator.Current { get { return Current; } }
        
        public static bool IsFirst = true;
        public bool MoveNext()
        {
            try
            {
                if (IsFirst)
                {
                    Current = Collection<Transport>.TreeNodes[0];
                    IsFirst = false;
                }
                else Current = Collection<Transport>.TreeNodes[Collection<Transport>.TreeNodes.IndexOf(Current) + 1];
                return true;
            }
            catch { return false; }
        }
        public void Reset()
        {
            
        }

        public void Dispose()
        {
            
           

        }
        
       

    }
}
