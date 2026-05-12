using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_LINQ
{
    public partial class Form1 : Form
    {
        private string[] words = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
        private int[] numbers = { 1, 8, 6, 4, 3, 7, 9, 0, 2, 5 };
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (int n in numbers)
            {
                listBoxOriginal.Items.Add(n);
            }
        }

        private void buttonSplit_Click(object sender, EventArgs e)
        {
            IEnumerable<int> queryPivotLarge = null, queryPivotSmall = null;
            if (radioButtonOdd.Checked == true)
            {
                queryPivotLarge =
                    from _numbers in numbers
                    where _numbers > int.Parse(textBoxPivot.Text)
                    where _numbers % 2  == 1
                    select _numbers;

                queryPivotSmall = 
                    from _numbers in numbers
                    where _numbers < int.Parse(textBoxPivot.Text)
                    where _numbers % 2 == 1
                    select _numbers;
            }

            else if(radioButtonEven.Checked == true)
            {
                queryPivotLarge =
                    from _numbers in numbers
                    where _numbers > int.Parse(textBoxPivot.Text)
                    where _numbers % 2 == 0
                    select _numbers;

                queryPivotSmall =
                    from _numbers in numbers
                    where _numbers < int.Parse(textBoxPivot.Text)
                    where _numbers % 2 == 0
                    select _numbers;
            }

            else
            {
                queryPivotLarge =
                    from _numbers in numbers
                    where _numbers > int.Parse(textBoxPivot.Text)
                    select _numbers;

                queryPivotSmall =
                    from _numbers in numbers
                    where _numbers < int.Parse(textBoxPivot.Text)
                    select _numbers;
            }

            foreach (int large in queryPivotLarge)
            {
                listBoxLarger.Items.Add(large);
            }

            foreach(int small in queryPivotSmall)
            {
                listBoxSmaller.Items.Add(small);
            }
        }

        private void radioButtonOdd_CheckedChanged(object sender, EventArgs e)
        {
            listBoxLarger.Items.Clear();
            listBoxSmaller.Items.Clear();
        }

        private void textBoxPivot_TextChanged(object sender, EventArgs e)
        {
            listBoxLarger.Items.Clear();
            listBoxSmaller.Items.Clear();
        }

        private void buttonAscending_Click(object sender, EventArgs e)
        {
            listBoxSort.Items.Clear();
            //Query Creation
            IEnumerable<int> queryAscending =
                from _numbers in numbers
                orderby _numbers
                select _numbers;
            //Query Execution
            foreach (int _number in queryAscending)
            {
                listBoxSort.Items.Add(_number);
            }
        }

        private void buttonDescending_Click(object sender, EventArgs e)
        {
            listBoxSort.Items.Clear();
            //Query Creation
            IEnumerable<int> queryDescending =
                from _numbers in numbers
                orderby _numbers descending
                select _numbers;
            //Query Execution
            foreach (int _number in queryDescending)
            {
                listBoxSort.Items.Add(_number);
            }
        }

        private void buttonWords_Click(object sender, EventArgs e)
        {
            //Query Creation
            IEnumerable<string> queryWords =
                from _numbers in numbers
                select words[_numbers];
            //Query Execution
            foreach (string w in queryWords)
            {
                listBoxWords.Items.Add(w);
            }
        }
    }
}
