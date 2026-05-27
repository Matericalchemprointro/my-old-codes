using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Linq521text
{
  
    
    

    public partial class Form1 : Form
    {
        // 静态数据源（内存集合）
        static List<Student> students = new List<Student>();
        static List<Classroom> classrooms = new List<Classroom>();

        // 定义一个本地XML文件名
        static string xmlPath = "StudentData.xml";
        public Form1()
        {
            InitializeComponent();

            // 窗体创建时，立刻初始化基础数据
            InitStudentData();
        }

        // 1. 初始化数据方法
        public static void InitStudentData()
        {
            students.Clear();
            classrooms.Clear();

            // 添加学生测试数据
            students.Add(new Student(2077, "西门庆", 35, "男"));
            students.Add(new Student(2077, "潘金莲", 23, "女"));
            students.Add(new Student(2042, "张同学1", 18, "男"));
            students.Add(new Student(2042, "张同学2", 19, "男"));
            students.Add(new Student(2066, "张同学3", 20, "男"));
            students.Add(new Student(2066, "张同学4", 22, "女"));
            students.Add(new Student(2008, "张同学5", 25, "女"));

            // 添加班级测试数据
            classrooms.Add(new Classroom(2077, "赛博朋克班"));
            classrooms.Add(new Classroom(2042, "战地风云班"));
            classrooms.Add(new Classroom(2066, "彩虹六号班"));
            classrooms.Add(new Classroom(2008, "侠盗猎车班"));

            // ➕ 在这里添加：用 LINQ to XML 将数据序列化并保存到本地
            XElement root = new XElement("School",
                new XElement("Students",
                    from s in students
                    select new XElement("Student",
                        new XAttribute("Id", s.ClassroomId),
                        new XElement("Name", s.Name),
                        new XElement("Age", s.Age),
                        new XElement("Sex", s.Sex)
                       
                    )
                )
            );
            root.Save(xmlPath); // 自动保存在程序运行的 bin/Debug 目录下
        }

        // 2. 窗体加载事件：左上和右上表格默认显示所有数据
        public void Form1_Load(object sender, EventArgs e)
        {
            CenterToScreen();

            // 核心修复：直接使用类名或当前上下文的静态变量赋值
            dataGridView1.DataSource = classrooms.ToList();
            dataGridView2.DataSource = students.ToList();
        }

        #region LINQ 核心业务逻辑封装 (解决 var 返回值报错)

        // 基础查询：获取所有班级
        public static List<Classroom> GetAllClasses()
        {
            return classrooms;
        }

        // 按班级 ID 查询学生（带健壮性检查：若ID不存在，返回空列表）
        public static List<Student> GetStudentsByClassroomId(int classroomId)
        {
            // 如果班级列表中根本没有这个ID，说明输入错误，直接返回空列表
            if (!classrooms.Any(c => c.ClassroomId == classroomId))
            {
                return new List<Student>();
            }
            return students.Where(s => s.ClassroomId == classroomId).ToList();
        }

        // 按名字模糊查询学生（私有方法）
        private IEnumerable<Student> SearchStudentsByName(string name)
        {
            var query = from s in students
                        where s.Name.Contains(name)
                        select s;
            return query;
        }

        // 按年龄从高到低排序
        public static List<Student> GetStudentsOrderByAgeDesc()
        {
            return students.OrderByDescending(s => s.Age).ToList();
        }

        // 按性别分组统计（核心修正：返回值改为万能的 object）
        public static object GetStatisticsBySex()
        {
            var query = from s in students
                        group s by s.Sex into g
                        select new
                        {
                            性别 = g.Key,
                            人数 = g.Count()
                        };
            return query.ToList();
        }

        // 多表联合查询：查看所有 (班级名称, 学生姓名, 性别)
        public static object GetAllStudentDetails()
        {
            var query = from s in students
                        join c in classrooms on s.ClassroomId equals c.ClassroomId
                        select new
                        {
                            班级名称 = c.ClassroomName, 
                            学生姓名 = s.Name,
                            性别 = s.Sex
                        };
            return query.ToList();
        }

        // 按班级分组统计人数
        public static object GetStatisticsByClass()
        {
            var query = from s in students
                        join c in classrooms on s.ClassroomId equals c.ClassroomId
                        group s by c.ClassroomName into g
                        select new
                        {
                            班级名称 = g.Key,
                            人数 = g.Count()
                        };
            return query.ToList();
        }

        // 按班级名称查询学生信息（多表关联条件查询）
        public static List<Student> GetStudentsByclassroomName(string classroomName)
        {
            var query = from s in students
                        join c in classrooms on s.ClassroomId equals c.ClassroomId
                        where c.ClassroomName.Contains(classroomName)
                        select s;
            return query.ToList();
        }

        #endregion

        #region 按钮点击事件（全自动绑定与展现）

        // 左上角：“查询班级” 按钮
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtClass.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                dataGridView1.DataSource = classrooms.ToList();
            }
            else
            {
                dataGridView1.DataSource = classrooms.Where(c => c.ClassroomName.Contains(keyword)).ToList();
            }
        }

        // 右上角：“模糊查询学生姓名” 按钮
        private void btnMHSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtStuName.Text.Trim();
            var result = SearchStudentsByName(keyword);
            dataGridView2.DataSource = result.ToList();
        }

        // 按钮：刷新班级列表
        private void btnSearchclass_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = GetAllClasses().ToList();
        }

        // 按钮：刷新学生列表
        private void btnSearchStu_Click(object sender, EventArgs e)
        {
            dataGridView2.DataSource = students.ToList();
        }

        // 按钮：按年龄从大到小排序
        private void btnAgePXlittle_Click(object sender, EventArgs e)
        {
            var data = GetStudentsOrderByAgeDesc();
            // 兼容性处理：如果你的表格叫 dgvResult 就用 dgvResult，否则用 dataGridView2
            try { dataGridView2.DataSource = data; }
            catch { dataGridView3.DataSource = data; }
            //// LINQ 降序排序，结果精准丢进下方的大表格 dataGridView3
            dataGridView2.DataSource = students.OrderByDescending(s => s.Age).ToList();
        }

        // 按钮：按性别分组统计
        private void btnGroupSEX_Click(object sender, EventArgs e)
        {
            var data = GetStatisticsBySex();
            try { dataGridView2.DataSource = data; }
            catch { dataGridView2.DataSource = data; }
        }

        // 按钮：多表联合查询（看所有班级+学生+性别详情）
        private void btnlookAllclassSTU_Click(object sender, EventArgs e)
        {
            var data = GetAllStudentDetails();
            try { dataGridView3.DataSource = data; }
            catch { dataGridView3.DataSource = data; }
        }

        // 按钮：按班级分组统计人数
        private void btnGroupClass_Click(object sender, EventArgs e)
        {
            var data = GetStatisticsByClass();
            try { dataGridView3.DataSource = data; }
            catch { dataGridView3.DataSource = data; }
        }

        // 最下方按钮：根据输入的班级名称，查询出该班级的所有学生
        private void btnclassSearch_Click(object sender, EventArgs e)
        {
            string className = txtClass.Text.Trim();
            var data = GetStudentsByclassroomName(className);
            try { dataGridView3.DataSource = data; }
            catch { dataGridView3.DataSource = data; }
        }

        //新增其他功能点
        // ➕ 功能点 1：右键点击“修改选中学生名字”
        private void 修改选中学生名字ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. 获取 dataGridView2 中当前选中的那一行数据
            if (dataGridView2.CurrentRow != null)
            {
                // 拿到当前行绑定的学生实体对象
                Student selectedStu = dataGridView2.CurrentRow.DataBoundItem as Student;

                if (selectedStu != null)
                {
                    // 2. 模拟修改（实际开发可以用弹窗让用户输入，这里直接用代码修改演示）
                    string oldName = selectedStu.Name;
                    selectedStu.Name = oldName + "【已修改】";

                    // 3. 同步修改本地 XML 文件中对应节点的数据 (LINQ to XML 查询并修改)
                    XElement root = XElement.Load(xmlPath);

                    // 使用 LINQ 找出 XML 里 Id 等于当前选中学生 Id 的那个节点
                    var targetXmlNode = (from el in root.Descendants("Student")
                                         where (int)el.Attribute("Id") == selectedStu.ClassroomId
                                         select el).FirstOrDefault();

                    if (targetXmlNode != null)
                    {
                        // 修改 XML 节点的值
                        targetXmlNode.Element("Name").Value = selectedStu.Name;
                        root.Save(xmlPath); // 重新保存 XML
                    }

                    // 4. 刷新前台 dataGridView2 的显示
                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = students.ToList();

                    MessageBox.Show($"成功将【{oldName}】更新为【{selectedStu.Name}】，并同步写入 XML！");
                }
            }
        }

        // ➕ 功能点 2：右键点击“从 XML 重新加载数据” (LINQ to XML 解析数据并喂给表格)
        private void 从XML重新加载ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!System.IO.File.Exists(xmlPath))
            {
                MessageBox.Show("本地 XML 数据文件不存在！");
                return;
            }

            // 使用 LINQ to XML 读取并解析本地文件，直接转换回内存对象集合
            XElement root = XElement.Load(xmlPath);

            var xmlStudents = from el in root.Descendants("Student")
                              select new
                              {
                                  学号 = (int)el.Attribute("Id"),//嗯哼？？
                                  姓名 = el.Element("Name").Value,
                                  年龄 = (int)el.Element("Age"),
                                  性别 = el.Element("Sex").Value,
                                  班级编号 = (int)el.Element("ClassroomId")
                              };

            // 把用 LINQ 从 XML 捞出来的最新数据，直接绑定到下面的大表格（dataGridView3）进行对比展示
            dataGridView3.DataSource = xmlStudents.ToList();
            MessageBox.Show("已成功通过 LINQ to XML 读取本地文件，并将最新结果渲染至 dataGridView3！");
        }
        #endregion

        private void btnXMLnew_Click(object sender, EventArgs e)
        {
            // 1. 定义你的绝对路径
            string path = @"D:\project\WinFormsApp_Exercise\Linq521text\StudentData.xml";

            try
            {
                // 2. 重点重点：直接用 XElement 作为根节点，并把末尾多余且自相矛盾的 XDD 删掉
                XElement root = new XElement("School",
                    new XElement("Students",
                        from s in students
                        select new XElement("Student",
                            // 重点：这里的 Id 要绑定学生唯一的标识，不要再绑定 ClassId 啦！
                            // 如果你的 Student 类里唯一标识叫 Id 或者学号，请对齐它（比如 s.Id）
                            new XAttribute("Id", s.ClassroomId),
                            new XElement("Name", s.Name),
                            new XElement("Age", s.Age),
                            new XElement("Sex", s.Sex),
                            new XElement("ClassroomId", s.ClassroomId)
                        )
                    )
                );

                // 3. 保存文件并弹窗提示
                root.Save(path);
                MessageBox.Show("已成功生成并导出 XML 文件！", "提示");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"生成 XML 失败：{ex.Message}");
            }
            /* string path = "D:\\project\\WinFormsApp_Exercise\\Linq521text\\StudentData.xml";
             * 创建 XML 文件的核心代码（修复版本：直接用 XElement 作为根节点，去掉多余的 XDD 定义和引用）
             * XDocument XDD = new XDocument(); // 这行代码可以保留，但不需要在创建 XElement 时引用它了
             * doc.declaration = new XDeclaration("1.0", "utf-8", "yes"); // 这行代码也可以保留，设置 XML 声明
             * 创建注释节点
             * xcomment xc = new XComment("这是一个学生信息的 XML 文件，包含了学生的基本信息和所属班级。");
             * doc.Add(xc); // 把注释添加到文档中
             XDocument XDD = new XElement("School",
                 new XElement("Students",
                     from s in students
                     select new XElement("Student",
                         new XAttribute("Id", s.ClassroomId),
                         new XElement("Name", s.Name),
                         new XElement("Age", s.Age),
                         new XElement("Sex", s.Sex),
                         new XElement("ClassroomId", s.ClassroomId)

                 )
             ), XDD);

             XDD.Save(path);
             MessageBox.Show("已成功生成 XML 文件！");*/
        }

        private void btnLinqBL_Click(object sender, EventArgs e)
        {
            //使用Linq遍历学生节点的子节点
            var newElement = from s in students
                             where s.Age > 20
                             select s;
            foreach (var item in newElement)
            {
                MessageBox.Show(item.Name);
            }
        }
    }
}