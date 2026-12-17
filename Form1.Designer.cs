namespace PomodoroTimer;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private Label label1;
    private Button button1;
    private Button button2;
    private System.Windows.Forms.Timer timer1;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        label1 = new Label();
        button1 = new Button();
        button2 = new Button();
        timer1 = new System.Windows.Forms.Timer(components);
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Microsoft JhengHei UI", 36F, FontStyle.Bold);
        label1.Location = new Point(95, 45);
        label1.Name = "label1";
        label1.Size = new Size(155, 61);
        label1.TabIndex = 0;
        label1.Text = "25:00";
        // 
        // button1
        // 
        button1.Font = new Font("Microsoft JhengHei UI", 12F);
        button1.Location = new Point(65, 135);
        button1.Name = "button1";
        button1.Size = new Size(100, 40);
        button1.TabIndex = 1;
        button1.Text = "開始";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Font = new Font("Microsoft JhengHei UI", 12F);
        button2.Location = new Point(185, 135);
        button2.Name = "button2";
        button2.Size = new Size(100, 40);
        button2.TabIndex = 2;
        button2.Text = "重設";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // timer1
        // 
        timer1.Interval = 1000;
        timer1.Tick += timer1_Tick;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(350, 220);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(label1);
        Name = "Form1";
        Text = "番茄鐘";
        ResumeLayout(false);
        PerformLayout();
    }
}