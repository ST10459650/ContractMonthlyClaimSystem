using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;


namespace ContractMonthlyClaimSystem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ClaimService _service;  //field declaration
        public MainWindow()
        {
            InitializeComponent();

            // initialize service that holds the in-memory collections
            _service = new ClaimService();

            // bind UI lists to the service collections

            dgAllClaims.ItemsSource = _service.AllClaims;
            dgAllClaims.ItemsSource = _service.AllClaims;
            dgMyClaims.ItemsSource = _service.MyClaims;

            txtNote.Text = "Note: Prototype only. No backend or persistent storage yet. UI demo only.";

            // set default date

            dpDate.SelectedDate = DateTime.Now;
        }

        private void BtnUpload_Click(object sender, RoutedEventArgs e)
        {

            var dlg = new OpenFileDialog();
            dlg.Title = "Select Supporting Document (prototype)";
            dlg.Filter = "All files (*.*) |*.* ";
            if (dlg.ShowDialog() == true)
            {
                txtSupportDoc.Text = System.IO.Path.GetFileName(dlg.FileName);
            }
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {

            // Basic front-end validation only - this is a UI prototype
            if (string.IsNullOrWhiteSpace(txtLecturer.Text) || string.IsNullOrWhiteSpace(txtDescription.Text) || string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please fill Lecturer, Description and Amount fields (prototype validation).", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, NumberStyles.Currency, CultureInfo.InvariantCulture, out decimal amount))
            {
                MessageBox.Show("Amount must be a number (e.g. 1250.00).", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var claim = new Claim  // Create a new Claim object using form values entered by the user (prototype only).
            {
                LecturerName = txtLecturer.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Amount = amount,
                DateSubmitted = dpDate.SelectedDate ?? DateTime.Now, // Use today's date if no date is selected.
                SupportingDocumentName = txtSupportDoc.Text,
                Status = "Submitted (prototype)"   // Hard-coded status for prototype stage.

            };

            // Add claim to the in-memory ClaimService list (no database in Part 1).

            _service.AddClaim(claim);
            MessageBox.Show("Claim added to prototype UI. In Part 2 this will submit to a backend and persist.", "Prototype: Submitted", MessageBoxButton.OK, MessageBoxImage.Information); // Notifying the user that in Part 2 this would connect to a backend and persist data.

            // Clear form
            txtDescription.Text = string.Empty;
            txtAmount.Text = string.Empty;
            txtSupportDoc.Text = string.Empty;
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)  // Should  be able to clear all form input fields manually
        {
            txtDescription.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }

        private void BtnVerify_Click(object sender, RoutedEventArgs e) // Button for the Programme Coordinator to "Verify" a selected claim.
        {
            if (dgAllClaims.SelectedItem is Claim sel)  // Ensure a row is selected in the claims DataGrid.
            {
                MessageBox.Show($"Prototype: 'Verify' clicked for claim by {sel.LecturerName}. In Part 2 this will run verification workflows.", "Prototype Action", MessageBoxButton.OK, MessageBoxImage.Information); // Show prototype feedback. In Part 2, business logic for verification will be added here.

                _service.VerifyClaim(sel); // Mark the claim as Verified (prototype).
                dgAllClaims.Items.Refresh();  // Refresh DataGrids so the new status is displayed immediately.
                dgMyClaims.Items.Refresh();
                dgManagerClaims.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Select a claim row first(prototype).", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning); // If no row is selected, warn the user.
            }
        }

       private void BtnApprove_Click(object sender, RoutedEventArgs e)  // Button click for the Programme Coordinator to "Approve" a selected claim.
        {
            if (dgAllClaims.SelectedItem is Claim sel)
            {
                MessageBox.Show($"Prototype: 'Approve' clicked for claim by {sel.LecturerName}. Final approval workflows come in Part 2.", "Prototype Action", MessageBoxButton.OK, MessageBoxImage.Information);
                _service.ApproveClaim(sel);
                dgAllClaims.Items.Refresh();
                dgMyClaims.Items.Refresh();
                dgManagerClaims.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Select a claim row first (prototype).", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }
        
    }
}
    

