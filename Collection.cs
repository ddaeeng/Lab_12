using ClassLibrary1;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography;
using System.Xml.Linq;
namespace Lab_12
{

    public class Collection<T> : IEnumerable<TreeNode>, ICollection<TreeNode>
    {
       
       
       
        public TreeNode transports { get; set; }
        public List<TreeNode> treeNodes { get; set; }
        public int Count { get; set; }
        public Collection<T> collection { get; set; }

        public bool IsReadOnly => throw new System.NotImplementedException();

        public Collection()
        {
            transports = new TreeNode();
        }
        public Collection(int count)
        {

            Count = count;
            transports = IdealTree(Count, new TreeNode());
            transports = ConvertToSearchTree(transports);
            treeNodes = GetNodesList();
            
        }
        public Collection(Collection<T> c)
        {

            collection = c;
            transports = ConvertToSearchTree(c.transports);

        }
        public IEnumerator<TreeNode> GetEnumerator()
        {
            return new MyEnumerator(transports);
        }
        public static TreeNode IdealTree(int size, TreeNode t)
        {

            TreeNode root;
            int nl, nr;
            if (size == 0) { t = null; return t; }
            nl = size / 2;
            nr = size - nl - 1;
            Transport d = new Transport();
            d = Menu.CreateObjectRandom();
            root = new TreeNode(d);
            root.left = IdealTree(nl, root.left);
            root.right = IdealTree(nr, root.right);
            return root;
        }
        public static List<Transport> Temp = new List<Transport>();
        public static List<TreeNode> TreeNodes = new List<TreeNode>();
        public static void Run(TreeNode t)
        {

            if (t != null)
            {
                Run(t.left);
                Run(t.right);
                Temp.Add(t.data);
            }
        }
        public static void RunTreeNode(TreeNode t)
        {
            if (t != null)
            {
                RunTreeNode(t?.left);
                RunTreeNode(t?.right);
                TreeNodes.Add(t);
            }
        }

        public static void ShowTree(TreeNode t, int I, string text = "корень")
        {
            int count = 0;
            if (t != null)
            {
                string tab = "";

                ShowTree(t.left, I + 5, "левая");

                for (int i = 0; i < I; i++)
                {

                    tab += " ";
                    count++;
                    if (count <= 1)
                    {
                        tab += text;

                    }
                }



                Console.WriteLine(t.data.ToString(tab));

                ShowTree(t?.right, I + 5, "правая");


            }

        }
        public static int MaxHeight = 0;
        public static int FindTreeHeigth(TreeNode t, int Height = 0)
        {
            if (t.left != null)
            {
                FindTreeHeigth(t.left, Height + 1);
            }
            else if (t.right != null)
            {
                FindTreeHeigth(t.right, Height + 1);
            }
            else
            {
                MaxHeight = Height;
            }
            return MaxHeight;
        }
        public static TreeNode AddNode(TreeNode item, TreeNode source)
        {
            Temp.Clear();
            Run(source);
            Temp.Add(item.data);
           Transport []transports = Temp.ToArray();
            Array.Sort(transports, new WeightComparer());
            return Converter(transports.ToList());

        }
        public static TreeNode RemoveNode(TreeNode item, TreeNode source)
        {
            Temp.Clear();
            Run(source);
            Temp.Remove(item.data);
           Transport[] transports = Temp.ToArray();
            Array.Sort(transports, new WeightComparer());
            
            return Converter(transports.ToList());

        }

        public static TreeNode ConvertToSearchTree(TreeNode source)
        {
            Temp.Clear();
            Run(source);
            Transport[] transports = Temp.ToArray();

            Array.Sort(transports, new WeightComparer());
            return Converter(transports.ToList());
        }

        public static TreeNode Converter(List<Transport> transports)
        {
            TreeNode Root = null;
            if (transports.Count > 1)
            {

                int index = (transports.Count / 2);
                Root = new TreeNode(transports[index]);
                List<Transport> Left = transports.GetRange(0, index);
                List<Transport> Right = transports.GetRange(index + 1, transports.Count - index - 1);
                Root.left = Converter(Left);
                Root.right = Converter(Right);
            }
            else if (transports.Count == 1)
            {
                Root = new TreeNode(transports[0]);
            }
            else Root = null;
            return Root;
        }

        //public static  void Remove(TreeNode t)
        //{

        //    if (t != null)
        //    {
        //        Run(t?.left);
        //        Run(t?.right);
        //        t = null;
        //    }

        // }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        public List<TreeNode> GetNodesList()
        {
            TreeNodes.Clear();
           RunTreeNode(transports);
            return TreeNodes;

        }
        public void Add(TreeNode item)
        {
            transports = AddNode(item, transports);
            
        }
        public void AddRange()
        {
            Console.WriteLine("Введите количество элементов для добавления:");
            int input = Menu.ProcessIntInput(1, 100);
            Console.WriteLine("Добавлены:");
            for (int i = 0; i < input; i++)
            {
                TreeNode node = new TreeNode();
                node.data = Menu.CreateObjectRandom();
                this.Add(node);
                Console.WriteLine($"{node.data}");
            }
        }
        public void Clear()
        {
            throw new System.NotImplementedException();
        }

        public bool Contains(TreeNode item)
        {
            if (ContainsRec(item, transports) != null) return true;
            else return false;
        }
        public TreeNode FindTreeNode(int weight)
        {
            TreeNode res = FindTreeNodeRec(weight, transports);
            if (res != null) return res;
            else return null;
        }
        public TreeNode FindTreeNodeRec(int weight, TreeNode source)
        {
            if (source != null)
            {
                if (source.data.Weight < weight)
                {
                    return FindTreeNodeRec(weight, source.right);
                }
                else if (source.data.Weight > weight)
                {
                    return FindTreeNodeRec(weight, source.left);
                }
                else if (source.data.Weight == weight)
                {
                    return source;
                }
                else return null;
            }
            else return null;
        }
        public TreeNode ContainsRec(TreeNode item, TreeNode source)
        {
            if (source != null)
            {
                if (source.data.Weight < item.data.Weight)
                {
                    return ContainsRec(item, source.right);
                }
                else if (source.data.Weight > item.data.Weight)
                {
                    return ContainsRec(item, source.left);
                }
                else if (source.data.Weight == item.data.Weight)
                {
                    return item;
                }
                else return null;
            }
            else return null;

        }

        public void CopyTo(TreeNode[] array, int arrayIndex)
        {

            if (array == null) throw new ArgumentNullException("array");
            if (arrayIndex < 0) throw new ArgumentOutOfRangeException("index");
            if (array.Length > array.Length - arrayIndex) throw new ArgumentException("Количество элементов больше чем массив");
            CopyToRecursive(transports, array, arrayIndex);

        }
        public void CopyToRecursive(TreeNode node, TreeNode[] array, int index)
        {
            if (node == null) return;
            CopyToRecursive(node.left, array, index);
            foreach (TreeNode item in node)
            {
                if (index >= array.Length) { return; }
                array[index] = item;
                index++;
            }
            CopyToRecursive(node.right, array, index);
        }
        public object ShallowCopy()
        {
            Collection<T> newTree = new Collection<T>();
            newTree.transports = this.transports;
            return newTree;
           
        }
        public Collection<T> DeepCopy()
        {
            Collection<T> newTree = new Collection<T>();
            newTree.transports = CopyNodeRec(this.transports);
            return newTree;
        }
        public object Clone()
        {

            return new Collection<T>(this);
        }
        private TreeNode CopyNodeRec(TreeNode current)
        {
            if (current == null) return null;
            Transport val=current.data;
            if (current.data is ICloneable cloneable)
            {
                val = (Transport)cloneable.Clone();
            }
            TreeNode newNode = new TreeNode(val);
            newNode.left = CopyNodeRec(current.left);
            newNode.right = CopyNodeRec(current.right);
            return newNode;
        }

        public void RemoveRange()
        {
            bool flag = true;
            List<TreeNode> list = new List<TreeNode>();

            while (flag)
            {
                Console.WriteLine("Введите вес элемента для удаления(Введите 0 для остановки удаления):");
                int input = Menu.ProcessIntInput(0, (int)Math.Pow(10, 8));

                if (input == 0)
                {
                    break;
                }
                else
                {
                    TreeNode res = FindTreeNode(input);
                    if (res != null)
                    {
                        if (this.Remove(FindTreeNode(input))) Console.WriteLine("Успешно удален");
                        else Console.WriteLine("Ошибка при удалении");
                    }
                    else Console.WriteLine("Элемент не найден");


                }
            }
        }
        public bool Remove(TreeNode item)
        {
            try
            {

                transports = RemoveNode(item, transports);
                return true;
            }
            catch { return false; }

        }

        //public IEnumerator<TreeNode> GetEnumerator()
        //{
        //    return new MyEnumerator(transports);
        //}

        //IEnumerator IEnumerable.GetEnumerator()
        //{
        //    return GetEnumerator();
        //}
    }
}
