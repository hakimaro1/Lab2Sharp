using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.IO;

namespace TestList
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            memberList.Sorted = true;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (peopleList.Text.Length != 0)
            {
                memberList.Items.Add(peopleList.Text);
            }
            else MessageBox.Show("Выберите элемент из списка или введите новый");
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            while (memberList.CheckedIndices.Count > 0)
                memberList.Items.RemoveAt(memberList.CheckedIndices[0]);
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            // Очищаем ComboBox перед загрузкой
            peopleList.Items.Clear();

            // Создаем поток для чтения файла
            FileStream fStream = new FileStream("..\\..\\XMLData.xml", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            // Создаем XML-документ
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(fStream);

            // Заполняем ComboBox данными из XML
            for (int i = 0; i < xmlDoc.DocumentElement.ChildNodes.Count; i++)
            {
                peopleList.Items.Add(xmlDoc.DocumentElement.ChildNodes[i].InnerText);
            }

            // Закрываем поток
            fStream.Close();
        }
    }
}
