namespace MOPR7_HierarchyAnalysis
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        double[,] myArr = new double[6, 6];
        double[,] myArr1 = new double[6, 6];

        public Form1()
        {
            InitializeComponent();
            
            dataGridViewPareto.RowCount = 6;
            dataGridViewPareto1.RowCount = 6;
            GenArray();
            ShowArray();
            ShowArray1();
        }

        public void ShowArray()
        {
            dataGridViewPareto.ColumnCount = 7;

            for (int i = 0; i < 6; i++)
            {

                dataGridViewPareto.Rows[i].Cells[0].Value = "Вариант №" + (i + 1);

                for (int j = 0; j < 6; j++)
                {
                    dataGridViewPareto.Rows[i].Cells[j + 1].Value = myArr[i, j];
                }
            }
        }

        public void ShowArray1()
        {
            GenArray();
            dataGridViewPareto1.ColumnCount = 7;

            for (int i = 0; i < 6; i++)
            {

                dataGridViewPareto1.Rows[i].Cells[0].Value = "Вариант №" + (i + 1);

                for (int j = 0; j < 6; j++)
                {
                    dataGridViewPareto1.Rows[i].Cells[j + 1].Value = myArr[i, j];
                }
            }

        }

        public void GenArray()
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    if (i == j)
                    {
                        myArr[i, j] = 1.0;
                    }
                    else if (i < j)
                    {
                        myArr[i, j] = rnd.Next(1, 4);
                    }
                }
            }
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    if (i > j)
                    {
                        myArr[i, j] = Math.Round(1.0/myArr[j,i], 3);
                    }
                }
            }
        }

        public void ReadArray()
        {
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    myArr1[i, j] = Convert.ToDouble(dataGridViewPareto.Rows[i].Cells[j + 1].Value);
                    if (i == j) myArr1[i, j] = 1.0;
                }
            }
        }

        private double[] NormalMatrix(double[,] matrix)
        {
            var colSums = new double[6];
            var weights = new double[6];

            for (int j = 0; j < 6; j++)
            {
                for (int i = 0; i < 6; i++)
                {
                    colSums[j] += matrix[i, j];
                }
            }

            for (int i = 0; i < 6; i++)
            {
                double rowSum = 0;
                for (int j = 0; j < 6; j++)
                {
                    rowSum += matrix[i, j] / colSums[j];
                }
                weights[i] = Math.Round(rowSum / 6, 3);
            }

            return weights;
            //var sum = new double[6];
            //var norm_v = new double[6];
            //double summ = 0;

            //for (int i = 0; i < 10; i++)
            //{
            //    sum[i] = 1;
            //    for (int j = 0; j < 10; j++)
            //    {
            //        sum[i] *= matrix[i, j];
            //    }
            //    sum[i] = Math.Pow(sum[i], 1 / 9);
            //}

            //for (int i = 0; i < 10; i++)
            //{
            //    summ += sum[i];
            //}

            //for (int i = 0; i < 10; i++)
            //{
            //    norm_v[i] = sum[i] / summ;
            //}

            //return norm_v;
        }

        public double MaxZnM(double[,] matrix, double[] norm_v)
        {
            var sum = new double[6];
            var lmax = new double[6];
            double lmaxx = 0;

            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    sum[i] += matrix[j, i];
                }
            }

            for (int i = 0; i < 6; i++)
            {
                lmax[i] = sum[i] * norm_v[i];
            }

            for (int i = 0; i < 6; i++)
            {
                lmaxx += lmax[i];
            }

            return lmaxx;
        }

        public void Pareto()

        {
            ReadArray();
            label_acceptance.Text = "";
            label_vector.Text = "";
            var n = 6;
            ShowArray();
            var norm_v = NormalMatrix(myArr1);
            var lmax = MaxZnM(myArr1, norm_v);
            ShowArray1();

            for (int i = 0; i < n; i++) label_acceptance.Text += Convert.ToString(Math.Round(norm_v[i], 2)) + " ";

            var IC = (lmax - n) / (n - 1);
            var CC = 1.24;
            var OC = IC / CC;

            label_vector.Text = Convert.ToString(Math.Round(OC, 2));
            if (OC <= 0.1) label_vector.Text += " - матрица согласованная";
            else label_vector.Text += " - матрица не согласованная";

        }


        private void button_Calculate_Click(object sender, EventArgs e)
        {
            Pareto();
        }

        private void button_Array_Click(object sender, EventArgs e)
        {
            GenArray();
            ShowArray();
            ShowArray1();
        }

        private void button_ArrayOverwrite_Click(object sender, EventArgs e)
        {
            ReadArray();
            ShowArray1();
        }
    }
}
