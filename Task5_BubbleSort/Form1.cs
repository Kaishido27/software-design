namespace Task5_BubbleSort
{
    public partial class Form1 : Form
    {
        //Sample array
        int[] numbers = { 52, 12, 85, 23, 5, 90, 41, 18 };
        public Form1()
        {
            InitializeComponent();
        }



        private void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // Swap arr[j] and arr[j+1]
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            BubbleSort(numbers);
            listBoxArray.DataSource = numbers;
        }
    }
}
