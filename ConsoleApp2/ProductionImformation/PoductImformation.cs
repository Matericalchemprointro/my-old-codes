using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace ProductionImformation
{
    public partial class PoductImformation : Form
    {
        public PoductImformation()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            XmlDocument xmlDoc2 = new XmlDocument();
            //打开文件对话框
            OpenFileDialog ofd = new OpenFileDialog();
            DialogResult dr = ofd.ShowDialog(this);//这里我自己多加了一个this
            if (dr == DialogResult.OK) 
            {
            //获取选择的文件路径
            string filename = ofd.FileName;
                xmlDoc2.Load(filename);
                //获取根节点
                XmlElement root = xmlDoc2.DocumentElement;
                foreach (XmlElement proNode in root.ChildNodes)
                {
                    //创建商品对象
                    Production ps = new Production();
                    ps.PCode = proNode.GetAttribute("code");
                    ps.PName = proNode.ChildNodes[0].InnerText;
                    ps.PPrice = decimal.Parse(proNode.ChildNodes[1].InnerText.ToString());
                    ps.Remark = proNode.ChildNodes[2].InnerText;
                    List2.Add(ps);
                }
                Select2();


            }
            
            
            //xmlDoc2.Load()
        }
        public List<Production> List = new List<Production>();//存放商品数据的集合
        public List<Production> List2 = new List<Production>();//存放读取商品数据的集合
        /// <summary>
        /// 添加数据到几盒的按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //清空原来的历史数据
            listView2.Items.Clear();
            //获取用户输入的信息
            string code = txtNo.Text;
            string name = txtName.Text;
            decimal price = decimal.Parse(txtPrice.Text);
            string remark = txtRemark.Text;

            //创建商品对象p
            Production p = new Production(txtName.Text,txtNo.Text,decimal.Parse(txtPrice.Text),txtRemark.Text);
            //给商品对象赋值
            p.PCode = code;
            p.Remark = remark;
            p.PName = name;
            p.PPrice = price;
            //将商品对象添加到集合中
            List.Add(p);
            Select();
        }

        private void Select2()
        {
            //循环变量list集合将所有商品添加到listview上
            foreach (Production pro in List2)
            {

                //创建一个列表项
                ListViewItem item = new ListViewItem(pro.PCode);
                //将pro数据复制给列表项,就是创建列表
                item.SubItems.Add(pro.PName);
                item.SubItems.Add(pro.PPrice.ToString("C"));
                item.SubItems.Add(pro.Remark);

                //将列表项添加到listview项的几个钟
                listView2.Items.Add(item);
            }
        }

        private void Select()
        {
            //循环变量list集合将所有商品添加到listview上
            foreach (Production pro in List)
            {

                //创建一个列表项
                ListViewItem item = new ListViewItem(pro.PCode);
                //将pro数据复制给列表项,就是创建列表
                item.SubItems.Add(pro.PName);
                item.SubItems.Add(pro.PPrice.ToString("C"));
                item.SubItems.Add(pro.Remark);

                //将列表项添加到listview项的几个钟
                listView2.Items.Add(item);
            }
        }

        /// <summary>
        /// 保存集合中的商品到XML文档中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. 创建一个新的 XML 文档对象（相当于在内存中建立了一个空的 XML 文件）
            XmlDocument xml = new XmlDocument();//创建xml文档
             // 2. 创建 XML 的声明节点（即文件头：<?xml version="1.0" encoding="utf-8"?>）
            XmlDeclaration decNode = xml.CreateXmlDeclaration("1.0", "utf_8", null);
            // 3. 将声明节点添加到文档的最顶端
            xml.AppendChild(decNode);
            // 4. 创建一个名为 "Products" 的元素，作为所有商品的根节点
            XmlElement root = xml.CreateElement("Products");//商品集合根节点
            // 5. 开始遍历内存中的商品集合（List），准备将每个商品写入 XML
            foreach (Production p in List)
            {
                // 6. 为当前商品创建一个 "Product" 元素节点
                XmlElement product = xml.CreateElement("Product");
                // 7. 给 "Product" 节点添加一个名为 "code" 的属性，值为商品的编号 (p.PCode)
                product.SetAttribute("code",p.PCode);
                // 8. 创建 "name" 子节点
                XmlElement nameNode  = xml.CreateElement("name");
                // 9. 设置 "name" 节点的文本内容为商品名称
                nameNode.InnerText = p.PName;
                // 10. 创建 "price" 子节点
                XmlElement priceNode = xml.CreateElement("price");
                // 11. 设置 "price" 节点的文本内容为商品价格（格式化为货币格式，如 "$100.00"）
                nameNode.InnerText = p.PPrice.ToString("C");//老师说要去掉这里的C 否则会报错
                XmlElement remarkNode = xml.CreateElement("remark");
                nameNode.InnerText = p.Remark;

                product.AppendChild(nameNode);
                product.AppendChild(priceNode);
                product.AppendChild(remarkNode);

                root.AppendChild(product);
            }
            xml.AppendChild(root);

            //创建一个另存为duihuak
            SaveFileDialog sfd = new SaveFileDialog();
            //获取对话选择结果
            DialogResult dr = sfd.ShowDialog();
            if (dr == DialogResult.OK) { 
            //获取对话框选择的路径
            string path = sfd.FileName;
                //保存到选择的路径中
                xml.Save(path);
            
            }



        }
    }
}
