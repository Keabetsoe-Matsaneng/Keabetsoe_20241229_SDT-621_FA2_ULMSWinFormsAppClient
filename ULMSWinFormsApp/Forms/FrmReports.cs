using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                string reportType = cmbReportType.Text.Trim();
                string studentId = txtReportStudentId.Text.Trim();

                if (string.IsNullOrWhiteSpace(reportType))
                {
                    MessageBox.Show("Please select a report type",
                                    "Validation Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    cmbReportType.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(studentId))
                {
                    MessageBox.Show("Please select a student ID",
                                    "Validation Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    txtReportStudentId.Focus();
                    return;

                }

                if (!int.TryParse(studentId, out _))
                {
                    MessageBox.Show("Student ID must contain numbers only.",
                                    "Input Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    txtReportStudentId.Focus();
                    return;
                }

                Thread.Sleep(1000);

                StringBuilder report = new StringBuilder();

                report.AppendLine("===== ULMS REPORT =====");
                report.AppendLine("Report Type: " + reportType);
                report.AppendLine("Student ID Filter: " + studentId);
                report.AppendLine("Generated On: " + DateTime.Now);
                report.AppendLine();


                if (reportType == "Student Summary Report")
                {
                    report.AppendLine("Student Name: John Doe");
                    report.AppendLine("Programme: Software Engineering");
                    report.AppendLine("Status: Active");
                }
                else if (reportType == "Marks Report")
                {
                    report.AppendLine("Subject 1: 78");
                    report.AppendLine("Subject 2: 65");
                    report.AppendLine("Subject 3: 80");

                    double average = (78 + 65 + 80) / 3;

                    report.AppendLine("Average: " + average.ToString("F2"));
                }
                else if (reportType == "Enrollment Report")
                {
                    report.AppendLine("Course 1: Programming 1");
                    report.AppendLine("Course 2: Database Systems");
                    report.AppendLine("Semester: Semester 1");
                }
                else
                {
                    report.AppendLine("No report type selected.");
                }

                txtReportOutput.Text = report.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message,
                                "System Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            }
        }

        private void btnClearReport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
            txtReportStudentId.Clear();
            txtReportOutput.Clear();
            txtReportStudentId.Focus();
        }

        private void btnBackReport_Click(object sender, EventArgs e)
        {
            this.Close();
        }




    }
}
