using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Speech.Recognition;//引入语音合成命名空间

namespace AstrangeAPPwinform0402
{
    public partial class voiceText : Form
    {
        public voiceText()
        {
            InitializeComponent();
        }

        SpeechDetectedEventArgs speechDetectedEventArgs;//定义一个全局变量来记录语音检测事件的参数
        SpeechSynthesizer sync = new SpeechSynthesizer();//创建一个语音合成对象
        SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine();//创建一个语音识别引擎对象
        private object colorDialog1;

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //觸發源，sender是一个object类型的参数，表示触发事件的对象
            Button btn = (Button)sender;//将sender对象转换为Button类型
            //設置语音合成的属性參數，如语速、音量等
            sync.Rate = 0;//设置语速为正常
            sync.Volume = 100;//设置音量为最大
            //调用语音合成对象的Speak方法来朗读文本框中的内容
            sync.Speak(this.richTextBox1.Text);//通过this关键字来访问当前窗体的richTextBox1控件，并获取其文本内容


        }

        private void 左對齊ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.SelectionAlignment = HorizontalAlignment.Left;//将richTextBox1控件的选定文本对齐方式设置为左对齐

        }

        private void 右對齊ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.SelectionAlignment = HorizontalAlignment.Right;//将richTextBox1控件的选定文本对齐方式设置为右对齐
        }

        private void 居中ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.SelectionAlignment = HorizontalAlignment.Center;//将richTextBox1控件的选定文本对齐方式设置为居中对齐 
        }

        private void voiceText_Load(object sender, EventArgs e)
        {

        }

        private void darkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(45, 45, 48);//将当前窗体的背景颜色设置为暗色调
            this.ForeColor = Color.FromArgb(45, 45, 48);//将当前窗体的前景颜色设置为暗色调
            this.richTextBox1.BackColor = Color.FromArgb(45, 45, 48);//将richTextBox1控件的背景颜色设置为暗色调
            this.richTextBox1.ForeColor = Color.FromArgb(255, 255, 255);//将richTextBox1控件的前景颜色设置为亮色调，以便在暗色背景上显示文本内容
        }

        private void lightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(255, 255, 255);//将当前窗体的背景颜色设置为亮色调
        }

        private void biggerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.Font = new Font(this.richTextBox1.Font.FontFamily, this.richTextBox1.Font.Size + 2);//将richTextBox1控件的字体大小增加2个单位
        }

        private void smallerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.Font = new Font(this.richTextBox1.Font.FontFamily, this.richTextBox1.Font.Size - 2);//将richTextBox1控件的字体大小减少2个单位
        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {
            //
        }

        private void backgroudToolStripMenuItem_Click(object sender, EventArgs e)
           /* //你的代码报错是因为编译器认为 this.colorDialog1 是一个普通的 object 对象，而 object 类本身是没有 ShowDialog() 这个方法的。
                    如何解决这个问题
                    这通常是因为控件在声明时被定义为了 object 类型，或者在某些动态生成的代码中丢失了类型信息。
                    解决方法：强制类型转换
                    你需要告诉程序：“这个 colorDialog1 其实是一个 ColorDialog”。请在调用方法前加上(ColorDialog) 进行转换。*/
        {
            DialogResult result = ((ColorDialog)this.colorDialog1).ShowDialog();//显示一个颜色选择对话框，并将用户的选择结果存储在result变量中
            if (result == DialogResult.OK)//如果用户点击了对话框中的“确定”按钮
            {
                this.BackColor = ((ColorDialog)this.colorDialog1).Color;//将当前窗体的背景颜色设置为用户选择的颜色
            }

            }

        private void fontColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = ((ColorDialog)this.colorDialog1).ShowDialog();//显示一个颜色选择对话框，并将用户的选择结果存储在result变量中
            if (result == DialogResult.OK)//如果用户点击了对话框中的“确定”按钮
            {
                this.ForeColor = ((ColorDialog)this.colorDialog1).Color;//将当前窗体的背景颜色设置为用户选择的颜色
            }
        }

        private void 朗讀ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
