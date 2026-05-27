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

namespace XmltoLinqWithCameraTest522
{
    public partial class FrmMain : Form
    {
        // 工业习惯：把配置文件路径定义在最上面，方便以后修改
        //路径的规范写法System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XiangjiPeizhi.xml");
        private string xmlLujing = "D:\\project\\WinFormsApp_Exercise\\XmltoLinqWithCameraTest522\\XiangjiPeizhi.xml";
        public FrmMain()
        {
            InitializeComponent();
            CenterToScreen();
        }


        #region  功能 1：保存配置的通用核心逻辑 
        // ==========================================
        // 🚀 后续扩展预留区：以后你的 Halcon 相机句柄、
        // 采集线程、图像显示控件的变量，全部写在这里！
        // 例如：HObject ho_Image; HTuple hv_AcqHandle;
        // ==========================================
        //重点：不要在每个按钮底下写一堆散乱的代码，极其容易漏写参数，或者由于中途报错导致 XML
        //更新了，但相机根本没收到新参数，结果导致机械手按照老参数走，发生撞机翻车。把读写提炼成
        //了通用的 BaocunXiangjiPeizhi 函数。以后你在里面加上一行 Halcon 的修改参数指令，
        //就能实现“一键保存 = 写入文件 + 联动硬件”。两边数据绝对同步，这才叫工业级的安全。
        //在真实的工业自动化场景中，最危险的事情就是“界面显示的值”和“底层设备运行的值”不一致。
        private void BaocunXiangjiPeizhi(string xiangjiID, string kuan, string gao, decimal chicun, string jiekou)
        {
            XDocument doc;
            // 1. 检查文件是否存在，防止第一次运行崩溃
            if (System.IO.File.Exists(xmlLujing))
            {
                doc = XDocument.Load(xmlLujing);
            }
            else
            {
                // 不存在就现场创建一个根节点
                doc = new XDocument(new XElement("ShebeiPeizhi"));
            }

            // 2. 查找对应的相机节点 (比如 id="CameraA")
            var targetNode = doc.Root.Elements("Camera")
                                .FirstOrDefault(x => x.Attribute("id")?.Value == xiangjiID);

            if (targetNode != null)
            {
                // 找到了就直接覆盖更新
                targetNode.Element("Kuan").Value = kuan;
                targetNode.Element("Gao").Value = gao;
                targetNode.Element("Chicun").Value = chicun.ToString();
                targetNode.Element("Jiekou").Value = jiekou;
            }
            else
            {
                // 没找到就新建一个节点塞进去
                XElement newCam = new XElement("Camera",
                    new XAttribute("id", xiangjiID),
                    new XElement("Kuan", kuan),
                    new XElement("Gao", gao),
                    new XElement("Chicun", chicun.ToString()),
                    new XElement("Jiekou", jiekou)
                );
                doc.Root.Add(newCam);
            }

            // 3. 安全保存
            doc.Save(xmlLujing);

            // ==========================================
            // 🚀 Halcon 联动预留区：
            // 以后配置保存成功后，可以直接在这里调用 Halcon 的 SetParam 更改相机参数
            // 防止在线上生产时，因为参数没对齐导致机械撞机
            // ==========================================
        }

        #endregion
        
        private void FrmMain_Load(object sender, EventArgs e)
        {
          
        }
        #region CameraB 的按钮事件
        private void btnBgengxin_Click(object sender, EventArgs e)
        {
            if (!System.IO.File.Exists(xmlLujing)) return;

            XDocument doc = XDocument.Load(xmlLujing);
            var camB = doc.Root.Elements("Camera").FirstOrDefault(x => x.Attribute("id")?.Value == "CameraB");

            if (camB != null)
            {
                txtBkuan.Text = camB.Element("Kuan")?.Value ?? "1440";
                txtBgao.Text = camB.Element("Gao")?.Value ?? "900";

                if (decimal.TryParse(camB.Element("Chicun")?.Value, out decimal cc))
                {
                    numBchicun.Value = cc;
                }

                string jk = camB.Element("Jiekou")?.Value ?? "";
                rdoBcxp.Checked = (jk == "CXP");
                rdoBusb.Checked = (jk == "USB3.0");
                rdoBgige.Checked = (jk == "GigE");

                MessageBox.Show("CameraB 界面数据更新成功！", "提示");
            }
        }

        private void btnBbaocun_Click(object sender, EventArgs e)
        {
            string jiekou = "";
            if (rdoBcxp.Checked) jiekou = "CXP";
            else if (rdoBusb.Checked) jiekou = "USB3.0";
            else if (rdoBgige.Checked) jiekou = "GigE";

            BaocunXiangjiPeizhi("CameraB", txtBkuan.Text, txtBgao.Text, numBchicun.Value, jiekou);
            MessageBox.Show("CameraB 配置已安全写入 XML 文件！", "提示");
        }
        #endregion

        #region 绑定 CameraA 的按钮事件
        private void btnAgengxin_Click_1(object sender, EventArgs e)
        {
            if (!System.IO.File.Exists(xmlLujing))
            {
                MessageBox.Show("未找到配置文件，请先点击保存！", "警告");
                return;
            }

            XDocument doc = XDocument.Load(xmlLujing);
            var camA = doc.Root.Elements("Camera").FirstOrDefault(x => x.Attribute("id")?.Value == "CameraA");

            if (camA != null)
            {
                // 使用 ?.Value 保护，哪怕 XML 被别人不小心删改了某一项，也绝不崩溃
                txtAkuan.Text = camA.Element("Kuan")?.Value ?? "1440";
                txtAgao.Text = camA.Element("Gao")?.Value ?? "900";

                if (decimal.TryParse(camA.Element("Chicun")?.Value, out decimal cc))
                {
                    numAchicun.Value = cc;
                }

                string jk = camA.Element("Jiekou")?.Value ?? "";
                rdoAcxp.Checked = (jk == "CXP");
                rdoAusb.Checked = (jk == "USB3.0");
                rdoAgige.Checked = (jk == "GigE");

                MessageBox.Show("CameraA 界面数据更新成功！", "提示");
            }
        }

        private void btnAbaocun_Click_1(object sender, EventArgs e)
        {
            // 双击 CameraA 的 "保存配置" 按钮，把下面代码贴进去
            // 1. 获取界面数据
            string jiekou = "";
            if (rdoAcxp.Checked) jiekou = "CXP";
            else if (rdoAusb.Checked) jiekou = "USB3.0";
            else if (rdoAgige.Checked) jiekou = "GigE";

            // 2. 调用上面的核心逻辑
            BaocunXiangjiPeizhi("CameraA", txtAkuan.Text, txtAgao.Text, numAchicun.Value, jiekou);

            MessageBox.Show("CameraA 配置已安全写入 XML 文件！", "提示");
        }
        #endregion
    }
}
