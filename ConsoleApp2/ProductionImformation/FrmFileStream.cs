using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using System.Xml.Serialization;



namespace ProductionImformation
{
    /// <summary>
    /// 对文件操作需要用system.IO
    /// </summary>
    public partial class FrmFileStream : Form//不要用课程的名字给
    {
        public FrmFileStream()
        {
            InitializeComponent();
        }
        string path = "C:\\Users\\Administrator\\Desktop\\mydir";
        /// <summary>
        /// 写入数据到文本框
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnWrite_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();//打开文件对话框
            DialogResult dr = ofd.ShowDialog();
            string path = "";
            if (dr == DialogResult.OK)
            {
                 path = ofd.FileName;
            }
            //filestream的参数详解，1.文件路径，2.操作模式，3.对文件合作操作，4.文件分享权限
            //1.创建文件流对象
           FileStream fs = new FileStream(path,FileMode.Append,FileAccess.Write,FileShare.ReadWrite);
            //2.创建文件读写器
            StreamWriter sw = new StreamWriter(fs);
            //3.执行读写器操作，读取或写入数据
            sw.WriteLine(rtbWrite.Text);
            //4.关闭读写器
            sw.Close();
            //5.关闭文件流
            fs.Close();
        }

        private void btnReader_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();//打开文件对话框
            DialogResult dr = ofd.ShowDialog();//弹出对话框并保存对话框结果（点击对话框上的打开按钮返回ok）
            string path = "";//用来在if的外部定义路径可以支持在创建文件流中使用
            if (dr == DialogResult.OK)//判断是否选择了文件并打开
            {
                path = ofd.FileName;//将选择的文件路径保存到path中参与循环
            }
            //1.创建文件流对象
            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            //2.创建文件读写器
            StreamReader sr = new StreamReader(fs);
            //3.执行读写器操作，读取或写入数据
            rtbReader.Text = sr.ReadToEnd();
            //4.关闭读写器
            sr.Close();
            //5.关闭文件流
            fs.Close ();
        }

        /// <summary>
        /// 创建目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCreateContent_Click(object sender, EventArgs e)
        {
            //使用diretory(静态的)或diretoryinfo（非静态的）类操作文件夹目录,需要使用using.system.io
            FolderBrowserDialog fdb = new FolderBrowserDialog();
            DialogResult dr = fdb.ShowDialog();
            string path = "";
            if (dr == DialogResult.OK)
            {
                path = fdb.SelectedPath;
            }
            //使用静态类
            Directory.CreateDirectory(path+"//myDir");
            //使用非静态类
            DirectoryInfo dir2 = new DirectoryInfo(path);//Application.StartupPath
            dir2.Create();

        }

        /// <summary>
        /// 创建文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            string path1 = (path + "//myDir");
            File.Create(path1);
            MessageBox.Show("文件创建成功");

                //非静态方法
              



            /*// 假设创建一个叫 "test.txt" 的文件
            string filePath = path + "\\test.txt";

            if (!File.Exists(filePath))
            {
                // 创建文件并立即关闭流（using语句确保资源释放）
                using (FileStream fs = File.Create(filePath)) { }
                MessageBox.Show("文件创建成功！");
            }
            else
            {
                MessageBox.Show("文件已存在！");
            }*/
        }

        private void btnMoveContent_Click(object sender, EventArgs e)
        {
            string path2 = "C:\\Users\\Administrator\\Desktop\\mydir2";
            Directory.Move(path, path2);
            MessageBox.Show("目录移动成功");




            /*string sourceDir = path + "\\NewFolder";
            string targetDir = path + "\\MovedFolder"; // 移动后的新名字或位置

            if (Directory.Exists(sourceDir))
            {
                Directory.Move(sourceDir, targetDir);
                MessageBox.Show("目录移动成功！");
            }*/
        }

        private void btnMoveFile_Click(object sender, EventArgs e)
        {
            FileStream fs = null;//在外部声明是为了能让finally也能访问
            try
            {
                fs = new FileStream("test.txt", FileMode.Open);//尝试打开，也可能不存在或被占用
            }
            catch(FileNotFoundException ex)
            {
                MessageBox.Show("");
            }
            finally
            {

                if (fs != null)
                {
                    fs.Close();
                }
                MessageBox.Show("资源已释放，程序安全");
            }


            /* string sourceFile = path + "\\test.txt";
             string targetFile = path + "\\test_moved.txt";

             if (File.Exists(sourceFile))
             {
                 File.Move(sourceFile, targetFile);
                 MessageBox.Show("文件移动成功！");
             }*/
        }

        private void btnCopyContent_Click(object sender, EventArgs e)
        {
            string sourceDir = path + "\\NewFolder";
            string targetDir = path + "\\CopyOfFolder";

            // 调用辅助方法（见下方）
            CopyDirectory(sourceDir, targetDir);
            MessageBox.Show("目录复制完成！");
        }

        // 辅助方法：递归复制文件夹
        public static void CopyDirectory(string sourceDir, string targetDir)
        {
            Directory.CreateDirectory(targetDir);
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(targetDir, Path.GetFileName(file));
                File.Copy(file, destFile, true); // true 表示覆盖同名文件
            }
            foreach (string dir in Directory.GetDirectories(sourceDir))
            {
                string destDir = Path.Combine(targetDir, Path.GetFileName(dir));
                CopyDirectory(dir, destDir); // 递归调用
            }
        }

        /// <summary>
        /// 复制文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCopyFile_Click(object sender, EventArgs e)
        {
            string sourceFile = path + "\\test.txt";
            string targetFile = path + "\\test_copy.txt";

            if (File.Exists(sourceFile))
            {
                // 第三个参数 true 表示如果目标文件存在则覆盖
                File.Copy(sourceFile, targetFile, true);
                MessageBox.Show("文件复制成功！");
            }
        }

        /// <summary>
        /// 删除目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDeleteConten_Click(object sender, EventArgs e)
        {
            string path2 = "C:\\Users\\Administrator\\Desktop\\mydir2";
            if (Directory.Exists(path2))
            {
                Directory.Delete(path2);

                // true 表示递归删除该目录下的所有文件和子目录
                Directory.Delete(path2, true);
                MessageBox.Show("目录删除成功！");
            }
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            string filePath = path + "\\test.txt";

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                MessageBox.Show("文件删除成功！");
            }
        }

        /// <summary>
        /// 读取D盘并显示出来
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDsourDir_Click(object sender, EventArgs e)
        {
            string path3 = "D://";
            foreach (string dirPath in Directory.GetDirectories(path3))
            {
                //将文件夹的路径转换为文件夹独享
                DirectoryInfo dir = new DirectoryInfo(dirPath);
                //获取文件夹对象的名称
                string name = dir.Name;
                //创建一个节点，名称为文件夹的名称
                TreeNode tn = new TreeNode(name);
                //将节点路径存储在Tag属性上
                tn.Tag = dirPath;
                //给这个节点添加一个空的子节点用来显示+号中的
                treeView1.Nodes.Add(tn);
            }
            //获取目标路径的所有文件夹
            //string[] dirs = Directory.GetDirectories(path3);
            /*foreach (string item in dirs)
            {
                treeView1.Nodes.Add(item);
            }*/

        }

        /// <summary>
        /// 将要展开节点时触发
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            e.Node.Nodes.Clear();
            string path = e.Node.Tag.ToString();//获取展开的节点
            AddNode(path, e.Node);
            /*//将path转化为文件夹对象
            DirectoryInfo dir = new DirectoryInfo(path);
            foreach (DirectoryInfo item in dir.GetDirectories())
            {
                e.Node.Nodes.Add(item.Name);
            }*/
        }




        /// <summary>
        /// 专门用来找子节点的方法，将路径下的所有文件夹的名字添加到节点的子集中
        /// </summary>
        /// <param name="path">当前节点对应的文件夹的路径</param>
        /// <param name="node">当前节点</param>
        public void AddNode(string path,TreeNode node ){
            try//用try把可能会报错的代码包起来，以后实战会发现只要涉及到硬盘读写（IO操作）、网络请求、数据库连接，必须要写 try-catch。
            {
                DirectoryInfo dir = new DirectoryInfo(path);
                //循环遍历当前指导目录下的所有目录

                foreach (DirectoryInfo d in dir.GetDirectories())
                // 尝试获取子目录
                // 如果这里遇到“权限不足”的文件夹，程序不会崩溃，而是跳到下方的 catch
                {
                    TreeNode tn = new TreeNode(d.Name);
                    // 这里也是一个潜在风险点：如果 d.FullName 是受保护目录，下一层递归可能会炸
                    // 但我们会靠下一层递归里的 try-catch 来处理

                    // 这里加一个空的子节点是为了在 TreeView 上显示“+”号，方便展开
                    tn.Nodes.Add("");
                    tn.Tag = d.FullName;//存储全路径
                    node.Nodes.Add(tn);

                }
            }
            catch (UnauthorizedAccessException ex)
            {
                // 专门捕获“权限不足”的错误
                // 这里的逻辑可以是：什么都不做（跳过这个文件夹），或者记录日志
                 Console.WriteLine("无权访问: " + path);

            }
            catch (Exception ex)
            {
                // 捕获其他所有未知错误
                // 建议弹窗提示，或者写入日志
                MessageBox.Show($"读取目录出错：{path}\n错误信息：{ex.Message}");
                //老师说只要你写代码涉及到读文件、写文件、连网，请下意识地敲上 try-catch。
            }


        }

        /// <summary>
        /// 树节点变化后触发
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            //清空一下listview
            listView1.Items.Clear();
            //1.获取当前选择的节点的Tag属性值，对应文件夹的路径
            string path =e.Node.Tag.ToString();
            //2.根据路径创建目录对象
            DirectoryInfo dir = new DirectoryInfo(path);
            //3.有了对象之后，就可以获取对象下所有的子文件
            FileInfo[] arr = dir.GetFiles();
            //4.将所有子文件转变为列表项添加到listview中
            foreach (FileInfo file  in arr)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.Text = file.Name;
                //math.ceiling是返回大于或等于十进制最小整数值，再把length转化成可计算的decimal
                //length不是文件名字的长度，而是这个文件的内存占用的内存
                lvi.SubItems.Add((Math.Ceiling  ((decimal) file.Length/1024)).ToString());
                //扩展名上的字符串，也就是获取文件的类型
                lvi.SubItems.Add(file.Extension);
                //获取文件的全路径
                lvi.SubItems.Add(file.FullName);
                listView1.Items.Add(lvi);
            }
        }

        private void treeView1_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            using (FileStream fs = new FileStream("test.txt", FileMode.OpenOrCreate, FileAccess.Read)) ;
        }

        private void btnInitdata_Click(object sender, EventArgs e)
        {
            initdata();

        }

        /// <summary>
        /// 学生集合
        /// </summary>
        List<student> students = new List<student>();
        /// <summary>
        /// 初始化数据的方法
        /// </summary>
        public void initdata()
        {
            student s1 = new student("GC1001","Jerry",66);
            student s2 = new student("GC1002", "Jenny", 56);
            student s3 = new student("GC1003", "Jennie", 46);
            students.Add(s1); students.Add(s2); students.Add(s3);
            MessageBox.Show("初始化完成");
        }

        /// <summary>
        /// 序列化写入数据，序列化：是把家具拆解、打包进纸箱，并封好胶带（变成字节流/JSON），这样方便搬运（传输）或放进仓库（存储）。
        /// JSON 就是互联网世界里通用的“数据快递盒”。
        ///它的全称是 JavaScript Object Notation（JavaScript 对象表示法）。
        ///虽然名字里带着“JavaScript”，但它其实完全独立于编程语言。无论是你用的 C#、Python，还是前端的 JavaScript，大家都能毫无障碍地读懂和生成它。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnseri_Click(object sender, EventArgs e)
        {
            string path4 = path + "myfile.data";
            FileStream fs = new FileStream(path4,FileMode.Create,FileAccess.Write,FileShare.ReadWrite);
            //需要现在nut包按照资源到这个具体项目上
            //序列化list得到json格式的字符
            string jsonStr =  JsonConvert.SerializeObject(students);
            StreamWriter sw = new StreamWriter(fs,Encoding.UTF8);
            sw.Write(jsonStr);
            sw.Close();
            fs.Close();
            MessageBox.Show("已完成对象集合的序列化操作");
        }

        /// <summary>
        /// 反序列化：是到了新家，把纸箱拆开，把家具重新组装摆放好，让你能继续使用（还原为对象）。
        /// 对象：是你家里原本摆放好的家具、电器（在内存中，随时能用）。
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btndese_Click(object sender, EventArgs e)
        {
            string path4 = path + "myfile.data";
            FileStream fs = new FileStream(path4, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            StreamReader sr = new StreamReader(fs, Encoding.UTF8);
            string jsonStr = sr.ReadToEnd();
            List<student>list2 = JsonConvert.DeserializeObject<List<student>>(jsonStr);
            dgvSeri.DataSource = list2;
            sr.Close();
            fs.Close();

        }
        /// <summary>
        /// 将liststudent序列化成xml文档
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnxmlseri_Click(object sender, EventArgs e)
        {
            //文件路径path
            //创建文件流对象,using可以自动释放括号的对象
            using (FileStream fs = new FileStream(path,FileMode.Append,FileAccess.Write,FileShare.ReadWrite))
            {
                //创建序列化一个student类中的集合
                XmlSerializer sero = new XmlSerializer(typeof(List<student>));
                //执行序列化存储数据到文件流
                sero.Serialize(fs,students);
            }

        }

        /// <summary>
        /// 将xml反序列化成liststudent
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnxmldese_Click(object sender, EventArgs e)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
            {
                //创建xml序列化对象
                XmlSerializer sero = new XmlSerializer(typeof(List<student>));
                List<student>liststus = (List<student>)sero.Deserialize(fs);//把数据集合由对应的xml文件反序列化
                dgvSeri.DataSource = liststus;//显示在dgv控件上
            }
        }
    }
}
