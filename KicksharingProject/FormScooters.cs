using KicksharingProject.Models;

namespace KicksharingProject
{
    public partial class FormScooters : Form
    {
        public User CurrentUser { get; private set; }
        public bool isGuest { get; private set; }

        public FormScooters(User currentUser, bool isGuest)
        {
            InitializeComponent();

            CurrentUser = currentUser;
            this.isGuest = isGuest;

            lbUserName.Text = isGuest ? "Гость" : (CurrentUser?.FullName ?? "Гость");
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
             this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }
    }
}
