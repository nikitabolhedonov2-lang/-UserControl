using JIP_Buson_данных_ws_bfl_через_UserControl.FolderforModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JIP_Buson_данных_ws_bfl_через_UserControl
{
    public partial class MainForm : Form
    {
        private ModelDB db;
        private List<Table_Motorbike> motorbikes;
        private int currentIndex = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            db = new ModelDB();
            motorbikes = db.Table_Motorbike.ToList();
            LoadMotorbikes();
        }

        private void LoadMotorbikes()
        {
            if (motorbikes.Count == 0) return;

            // Заполняем первый UserControl
            if (currentIndex < motorbikes.Count)
            {
                userControlName1.Fill(motorbikes[currentIndex]);
                userControlName1.Visible = true;
            }

            // Заполняем второй UserControl
            if (currentIndex + 1 < motorbikes.Count)
            {
                userControlName2.Fill(motorbikes[currentIndex + 1]);
                userControlName2.Visible = true;
            }
            else
            {
                userControlName2.Visible = false;
            }

            // Обновляем кнопки навигации
            button1.Enabled = currentIndex > 0;  // btnPrevious
            button2.Enabled = currentIndex + 2 < motorbikes.Count;  // btnNext
        }

        private void button2_Click(object sender, EventArgs e)  // btnNext
        {
            if (currentIndex + 2 < motorbikes.Count)
            {
                currentIndex += 2;
                LoadMotorbikes();
            }
        }

        private void button1_Click(object sender, EventArgs e)  // btnPrevious
        {
            if (currentIndex - 2 >= 0)
            {
                currentIndex -= 2;
            }
            else
            {
                currentIndex = 0;
            }
            LoadMotorbikes();
        }
    }
}