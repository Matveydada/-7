using Salov7.BurgerBuilder;
using Salov7.DBCon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppPatternBuilder.BuilderBurger;
using WindowsFormsAppPatternBuilder.DBCon;

namespace Salov7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Model1 model = new Model1();

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            IBurgerBuilder burgerBuilder = new BurgerBuilder();
            BurgerDirector burgerDirector = new BurgerDirector(burgerBuilder);
            Burgers newBurger;

            if (comboBoxBurger.SelectedItem.ToString() == "Стандартный бургер")
            {
                newBurger = burgerDirector.BuildDefault();
            }
            else
            {
                newBurger = burgerDirector.BuildWithBacon();
            }

            try
            {
                model.Burgers.Add(newBurger);
                model.SaveChanges();
                MessageBox.Show("Бургер успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении бургера: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadData();
        }

        private void LoadData()
        {

            dataGridView1.DataSource = model.Burgers.ToList();
           
            comboBoxBurger.SelectedIndex = 0;
        }

    }
}
