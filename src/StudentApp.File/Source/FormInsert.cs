using System;
namespace StudentManagementFileMode
{
    public partial class FormInsert : Form
    {
        private string filePath => Form1.DataFilePath;

        public FormInsert()
        {
            InitializeComponent();
        }
        //raouf on est la
        // merouane on est la
        // Validate the form and save the student when all values are correct.
        private void SaveStudentButton_Click(object sender, EventArgs e)
        {
            if (!TryReadStudent(out string studentLine))
                return;

            File.AppendAllText(filePath, studentLine + Environment.NewLine);
            DialogResult = DialogResult.OK;
            Close();
        }

        // Read and validate all fields before creating the file record.
        private bool TryReadStudent(out string studentLine)
        {
            studentLine = string.Empty;
            string studentId = textBox1.Text.Trim();
            string firstName = textBox2.Text.Trim();
            string lastName = textBox3.Text.Trim();
            string address = richTextBox1.Text.Trim().Replace("\r", " ").Replace("\n", " ");
            string email = textBox4.Text.Trim();
            DateTime birthDate = dateTimePicker1.Value.Date;

            if (!int.TryParse(studentId, out _))
                return ShowValidationError("Student ID must be a valid number.", textBox1);

            if (!HasLettersOnly(firstName))
                return ShowValidationError("First Name must contain letters only.", textBox2);

            if (!HasLettersOnly(lastName))
                return ShowValidationError("Last Name must contain letters only.", textBox3);

            if (!IsValidBirthDate(birthDate))
                return ShowValidationError("The student's age must be between 17 and 30 years old.", dateTimePicker1);

            if (string.IsNullOrWhiteSpace(address))
                return ShowValidationError("Address cannot be empty.", richTextBox1);

            if (!email.EndsWith("@ensia.edu.dz", StringComparison.OrdinalIgnoreCase))
                return ShowValidationError("Email must end with @ensia.edu.dz!", textBox4);

            if (StudentIdExists(studentId))
                return ShowValidationError("A student with this ID already exists!", textBox1);

            studentLine = $"{studentId},{firstName},{lastName},{birthDate:dd/MM/yyyy},{address},{email}";
            return true;
        }

        private bool HasLettersOnly(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value.All(char.IsLetter);
        }

        private bool IsValidBirthDate(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            if (birthDate > today.AddYears(-age))
                age--;

            return birthDate <= today && age >= 17 && age <= 30;
        }

        private bool StudentIdExists(string studentId)
        {
            if (!File.Exists(filePath))
                return false;

            return File.ReadLines(filePath)
                .Select(line => line.Split(','))
                .Any(parts => parts.Length > 0 && parts[0].Trim() == studentId);
        }

        private bool ShowValidationError(string message, Control control)
        {
            MessageBox.Show(message);
            control.Focus();
            return false;
        }

        private void InsertForm_Load(object sender, EventArgs e)
        {
        }
    }
}
