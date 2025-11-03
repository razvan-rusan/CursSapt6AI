namespace LasloLee
{
    public partial class Form1 : Form
    {
        Map demo;
        public Form1()
        {
            InitializeComponent();
            demo = new Map();
            demo.Load(@"../../Input.txt");
            foreach (string s in demo.View()) { 
                listBox1.Items.Add(s);
            }

            Queue demoQueue = new Queue();
            demoQueue.Push(new TreeData(0, 0, 1));
            demoQueue.Push(new TreeData(0, 3, 2));
            demoQueue.Push(new TreeData(0, 3, 2));
            listBox1.Items.Add(demoQueue.View());
            TreeData t = demoQueue.Pop();
            listBox1.Items.Add(t.View());
            t = demoQueue.Pop();
            listBox1.Items.Add(t.View());
            t = demoQueue.Pop();
            listBox1.Items.Add(t.View());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
