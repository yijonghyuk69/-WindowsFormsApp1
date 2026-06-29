using System;
using System.Windows.Forms;
using System.Drawing;

namespace WindowsFormsApp1
{
    // 사용자가 직접 텍스트를 수정할 수 있도록 돕는 커스텀 입력 다이얼로그
    public class InputBoxForm : Form
    {
        private Label promptLabel;
        private TextBox inputTextBox;
        private Button okButton;
        private Button cancelButton;

        public string InputText { get; private set; }

        public InputBoxForm(string prompt, string title, string defaultValue)
        {
            InitializeComponent(prompt, title, defaultValue);
        }

        private void InitializeComponent(string prompt, string title, string defaultValue)
        {
            this.Text = title;
            this.Size = new Size(400, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            promptLabel = new Label() { Left = 20, Top = 20, Width = 350, Text = prompt };
            inputTextBox = new TextBox() { Left = 20, Top = 45, Width = 340, Text = defaultValue };
            okButton = new Button() { Text = "확인", Left = 190, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            cancelButton = new Button() { Text = "취소", Left = 280, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            okButton.Click += (s, e) => { 
                this.InputText = inputTextBox.Text; 
                this.Close(); 
            };

            this.Controls.Add(promptLabel);
            this.Controls.Add(inputTextBox);
            this.Controls.Add(okButton);
            this.Controls.Add(cancelButton);
            
            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
        }

        public static string Show(string prompt, string title, string defaultValue)
        {
            using (var form = new InputBoxForm(prompt, title, defaultValue))
            {
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK) return form.InputText;
                return defaultValue;
            }
        }

    }
}