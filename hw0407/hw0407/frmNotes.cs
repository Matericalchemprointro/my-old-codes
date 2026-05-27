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
using System.Speech.Synthesis;

namespace hw0407
{
    public partial class frmNotes : Form
    {
        public frmNotes()
        {
            InitializeComponent();
        }

        //實例化SpeechSynthesizer類
        SpeechSynthesizer sync = new SpeechSynthesizer(); 
        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.saveFileDialog1.ShowDialog();
            if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)//不要把File打反成Flie了！！！！！！！！！
            {
                //使用StreamWriter類將richTextBox1中的文本保存到指定的文件中
                string fileName = this.saveFileDialog1.FileName;//不要在string後面打一個點了！！！！

                //保存文件
                this.richTextBox1.SaveFile(fileName, RichTextBoxStreamType.PlainText);//使用RichTextBox的SaveFile方法来保存文件，指定文件名和保存格式

                //提示保存成功
                MessageBox.Show("文件保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void 左對齊ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.SelectionAlignment = HorizontalAlignment.Left;//反編譯的枚舉代碼
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            this.toolStripStatusLabel1.Text = "字數:" + this.richTextBox1.Text.Length;
        }

        private void 右對齊ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.SelectionAlignment = HorizontalAlignment. Right;//反編譯的枚舉代碼
        }

        private void 居中ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.SelectionAlignment = HorizontalAlignment.Center;//反編譯的枚舉代碼
        }

        private void 朗誦ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //觸發朗誦事件，將richTextBox1中的文本傳遞給SpeechSynthesizer類的Speak方法來朗誦文本

            //使用SpeechSynthesizer類的Speak方法來朗誦文本
            sync.Rate = 0;//設置朗誦速度，範圍從-10到10，默認值為0
            sync.Volume = 100;//設置朗誦音量，範圍從0到100，默認值為100

            //調用SpeechSynthesizer類的Speak方法來朗誦文本
            sync.SpeakAsync(this.richTextBox1.Text);
        }

        private void 文字顏色ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = ((ColorDialog)this.colorDialog1).ShowDialog();
            if (this.colorDialog1.ShowDialog() == DialogResult.OK)
            {
                this.richTextBox1.ForeColor = this.colorDialog1.Color;//將選擇的顏色應用於richTextBox1的前景色
            }
        }

        private void 背景顏色ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = this.colorDialog1.ShowDialog();
            if (result== DialogResult.OK)
            {
                this.richTextBox1.BackColor = this.colorDialog1.Color;//將選擇的顏色應用於窗體的背景色
            }
        }

        private void 放大ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.Font = new Font(this.richTextBox1.Font.FontFamily, this.richTextBox1.Font.Size + 2);
        }

        private void 縮小ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.richTextBox1.Font = new Font(this.richTextBox1.Font.FontFamily, this.richTextBox1.Font.Size - 2);
        }

        private void 朗讀ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
