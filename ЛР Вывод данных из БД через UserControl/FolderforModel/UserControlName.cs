using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JIP_Buson_данных_ws_bfl_через_UserControl.FolderforModel
{
    public partial class UserControlName : UserControl
    {
        public UserControlName()
        {
            InitializeComponent();
        }

        public void Fill(Table_Motorbike Motorbike)
        {
            label1.Text = Motorbike.ID.ToString();
            label2.Text = Motorbike.Model;
            label3.Text = Motorbike.Brand;
            label4.Text = Motorbike.Price.ToString("N0") + " руб.";
            label5.Text = Motorbike.Horsepower.ToString() + " л.с.";
            label6.Text = Motorbike.Mileage.ToString("N0") + " км";

            // Загрузка изображения
            try
            {
                string imagePath = $@"Pictures\{Motorbike.Picture}";
                if (System.IO.File.Exists(imagePath))
                {
                    pictureBox1.Image = Image.FromFile(imagePath);
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
            }
        }
    }
}