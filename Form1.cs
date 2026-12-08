namespace BaiTap3_WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true;

            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnSua.Click -= btnSua_Click;
            btnSua.Click += btnSua_Click;

            btnXoa.Click -= btnXoa_Click;
            btnXoa.Click += btnXoa_Click;

            listView1.SelectedIndexChanged -= listView1_SelectedIndexChanged;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textFirstName.Text) && string.IsNullOrWhiteSpace(textLastName.Text))
                return;

            var item = new ListViewItem(textFirstName.Text.Trim());
            item.SubItems.Add(textLastName.Text.Trim());
            item.SubItems.Add(textPhone.Text.Trim());
            listView1.Items.Add(item);

            ClearInputs();
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            var item = listView1.SelectedItems[0];
            item.Text = textFirstName.Text.Trim();
            item.SubItems[1].Text = textLastName.Text.Trim();
            item.SubItems[2].Text = textPhone.Text.Trim();

            ClearInputs();
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            listView1.Items.Remove(listView1.SelectedItems[0]);
            ClearInputs();
        }

        private void listView1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            var item = listView1.SelectedItems[0];
            textFirstName.Text = item.Text;
            textLastName.Text = item.SubItems[1].Text;
            textPhone.Text = item.SubItems[2].Text;
        }

        private void ClearInputs()
        {
            textFirstName.Clear();
            textLastName.Clear();
            textPhone.Clear();
            textFirstName.Focus();
        }

        private void button2_Click(object? sender, EventArgs e) { }
    }
}