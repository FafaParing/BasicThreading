using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BasicThreading
{
    public partial class FrmBasicThread : Form
    {
        public FrmBasicThread()
        {
            InitializeComponent();
        }

        private Thread ThreadA;
        private Thread ThreadB;

        private void btnRun_Click(object sender, EventArgs e)
        {
            ThreadA = new Thread(MyThreadClass.Thread1);
            ThreadB = new Thread(MyThreadClass.Thread1);

            Console.WriteLine("-Before starting thread- ");
            ThreadA.Name = "Thread A";
            ThreadB.Name = "Thread B";
          

            ThreadA.Start();
            ThreadB.Start();

            
            ThreadA.Join();
            ThreadB.Join();

            Console.WriteLine("-End of Thread-");
            label1.Text = "-End of Thread-";


        }
    }
}
