using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DragTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ListBoxDrop(listBox1,listBox2,listBox3,listBox4,listBox5,listBox6);
        }

        private void ListBoxDrop(params ListBox[] listboxs)
        {
            foreach(var lst in listboxs)
            {
                lst.AllowDrop = true;
                lst.MouseDown += new MouseEventHandler(lst_MouseDown);
                lst.DragOver += new DragEventHandler(lst_DragOver);
                lst.DragDrop += new DragEventHandler(lst_DragDrop);
            }
        }

        void lst_DragDrop(object sender, DragEventArgs e)
        {
            ListBox lst = (ListBox)sender;
            if (e.Data.GetDataPresent(DataFormats.StringFormat))
            {
                object item=(object)e.Data.GetData(DataFormats.StringFormat);
                lst.Items.Add(item);
            }
        }

        void lst_DragOver(object sender, DragEventArgs e)
        {
            e.Effect=DragDropEffects.All;
        }

        void lst_MouseDown(object sender, MouseEventArgs e)
        {
            ListBox lst= (ListBox)sender;
            if(lst.Items.Count == 0 || e.Button != MouseButtons.Left || lst.SelectedIndex == -1)
            {
                return;
            }
            int index = lst.SelectedIndex;
            object item = lst.Items[index];
            DragDropEffects dde = DoDragDrop(item, DragDropEffects.All);
            if (dde == DragDropEffects.All)
            {
                lst.Items.RemoveAt(lst.IndexFromPoint(e.X, e.Y));
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            listBox5.Items.Clear();
            listBox5.Items.Add("1");
            listBox5.Items.Add("2");
            listBox5.Items.Add("3");
            listBox5.Items.Add("4");
            listBox5.Items.Add("5");


        }
    }
}
