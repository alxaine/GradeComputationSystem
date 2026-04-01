using System;
using System.Windows.Forms;

namespace GradeComputationSystem
{
    public partial class Form1 : Form
    {
        // TextBox controls referenced by the compute logic. The designer file in this
        // workspace currently only declares the buttons, so ensure these exist to avoid
        // null-reference errors. If your designer already contains them, these fields
        // can be removed from here.
        private TextBox txtA1Score, txtA1Total, txtA2Score, txtA2Total;
        private TextBox txtSW1Score, txtSW1Total, txtSW2Score, txtSW2Total;
        private TextBox txtRec1Score, txtRec1Total, txtRec2Score, txtRec2Total;
        private TextBox txtLab1Score, txtLab1Total, txtLab2Score, txtLab2Total;

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private TextBox txtLab3Score, txtLab3Total, txtLab4Score, txtLab4Total;
        private TextBox txtQuiz1Score, txtQuiz1Total, txtQuiz2Score, txtQuiz2Total;
        private TextBox txtQuiz3Score, txtQuiz3Total;
        private TextBox txtLabExam1Score, txtLabExam1Total, txtLabExam2Score, txtLabExam2Total;
        private TextBox txtMidExamScore, txtMidExamTotal;
        private TextBox txtPrelim, txtMidterm, txtPresentationScore, txtPresentationTotal;
        private TextBox txtManuscriptScore, txtManuscriptTotal, txtFinals, txtFinalGrade;

        public Form1()
        {
            InitializeComponent();

            // Instantiate any TextBox controls that the designer doesn't provide so
            // event handlers and compute logic won't throw null-reference exceptions.
            // These instances are invisible unless you add them to the Controls collection
            // in the designer; they're created only to make the code-behind safe.
            txtA1Score = new TextBox(); txtA1Total = new TextBox();
            txtA2Score = new TextBox(); txtA2Total = new TextBox();
            txtSW1Score = new TextBox(); txtSW1Total = new TextBox();
            txtSW2Score = new TextBox(); txtSW2Total = new TextBox();
            txtRec1Score = new TextBox(); txtRec1Total = new TextBox();
            txtRec2Score = new TextBox(); txtRec2Total = new TextBox();
            txtLab1Score = new TextBox(); txtLab1Total = new TextBox();
            txtLab2Score = new TextBox(); txtLab2Total = new TextBox();
            txtLab3Score = new TextBox(); txtLab3Total = new TextBox();
            txtLab4Score = new TextBox(); txtLab4Total = new TextBox();
            txtQuiz1Score = new TextBox(); txtQuiz1Total = new TextBox();
            txtQuiz2Score = new TextBox(); txtQuiz2Total = new TextBox();
            txtQuiz3Score = new TextBox(); txtQuiz3Total = new TextBox();
            txtLabExam1Score = new TextBox(); txtLabExam1Total = new TextBox();
            txtLabExam2Score = new TextBox(); txtLabExam2Total = new TextBox();
            txtMidExamScore = new TextBox(); txtMidExamTotal = new TextBox();
            txtPrelim = new TextBox(); txtMidterm = new TextBox();
            txtPresentationScore = new TextBox(); txtPresentationTotal = new TextBox();
            txtManuscriptScore = new TextBox(); txtManuscriptTotal = new TextBox();
            txtFinals = new TextBox(); txtFinalGrade = new TextBox();
        }

        private double GetValidatedInput(string scoreText, string totalText)
        {
            if (!double.TryParse(scoreText, out double score))
                return 0.0;
            if (!double.TryParse(totalText, out double total) || total <= 0.0)
                return 0.0;
            return score / total;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            // SAMPLE: CLASS PERFORMANCE (PRELIM)
            double[] classPerf = new double[6];

            classPerf[0] = GetValidatedInput(txtA1Score.Text, txtA1Total.Text);
            classPerf[1] = GetValidatedInput(txtA2Score.Text, txtA2Total.Text);
            classPerf[2] = GetValidatedInput(txtSW1Score.Text, txtSW1Total.Text);
            classPerf[3] = GetValidatedInput(txtSW2Score.Text, txtSW2Total.Text);
            classPerf[4] = GetValidatedInput(txtRec1Score.Text, txtRec1Total.Text);
            classPerf[5] = GetValidatedInput(txtRec2Score.Text, txtRec2Total.Text);

            double classPerformance = 0;

            for (int i = 0; i < classPerf.Length; i++)
            {
                classPerformance += classPerf[i];
            }

            classPerformance /= classPerf.Length;

            // LAB EXERCISE
            double labExercise =
                (GetValidatedInput(txtLab1Score.Text, txtLab1Total.Text) +
                 GetValidatedInput(txtLab2Score.Text, txtLab2Total.Text) +
                 GetValidatedInput(txtLab3Score.Text, txtLab3Total.Text) +
                 GetValidatedInput(txtLab4Score.Text, txtLab4Total.Text)) / 4;

            // QUIZZES
            double quizzes =
                (GetValidatedInput(txtQuiz1Score.Text, txtQuiz1Total.Text) +
                 GetValidatedInput(txtQuiz2Score.Text, txtQuiz2Total.Text) +
                 GetValidatedInput(txtQuiz3Score.Text, txtQuiz3Total.Text)) / 3;

            // LAB EXAM
            double labExam =
                (GetValidatedInput(txtLabExam1Score.Text, txtLabExam1Total.Text) +
                 GetValidatedInput(txtLabExam2Score.Text, txtLabExam2Total.Text)) / 2;

            // WRITTEN EXAM
            double writtenExam = GetValidatedInput(txtMidExamScore.Text, txtMidExamTotal.Text);

            // PRELIM
            double prelim =
                (classPerformance * 0.10) +
                (labExercise * 0.10) +
                (quizzes * 0.20) +
                (labExam * 0.20) +
                (writtenExam * 0.40);

            txtPrelim.Text = prelim.ToString("F2");

            // 👉 MIDTERM = SAME STRUCTURE (reuse variables or duplicate controls)

            double midterm = prelim; // replace with actual midterm inputs
            txtMidterm.Text = midterm.ToString("F2");

            // 👉 FINALS (with FINAL PROJECT)

            double finalProject =
                (GetValidatedInput(txtPresentationScore.Text, txtPresentationTotal.Text) +
                 GetValidatedInput(txtManuscriptScore.Text, txtManuscriptTotal.Text)) / 2;

            double finals =
                (classPerformance * 0.05) +
                (labExercise * 0.10) +
                (quizzes * 0.20) +
                (finalProject * 0.25) +
                (writtenExam * 0.40);

            txtFinals.Text = finals.ToString("F2");

            // FINAL GRADE
            double finalGrade =
                (prelim * 0.33) +
                (midterm * 0.33) +
                (finals * 0.33);

            txtFinalGrade.Text = finalGrade.ToString("F2");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all TextBox fields used by the form
            foreach (var field in new[] {
                txtA1Score, txtA1Total, txtA2Score, txtA2Total,
                txtSW1Score, txtSW1Total, txtSW2Score, txtSW2Total,
                txtRec1Score, txtRec1Total, txtRec2Score, txtRec2Total,
                txtLab1Score, txtLab1Total, txtLab2Score, txtLab2Total,
                txtLab3Score, txtLab3Total, txtLab4Score, txtLab4Total,
                txtQuiz1Score, txtQuiz1Total, txtQuiz2Score, txtQuiz2Total,
                txtQuiz3Score, txtQuiz3Total, txtLabExam1Score, txtLabExam1Total,
                txtLabExam2Score, txtLabExam2Total, txtMidExamScore, txtMidExamTotal,
                txtPrelim, txtMidterm, txtPresentationScore, txtPresentationTotal,
                txtManuscriptScore, txtManuscriptTotal, txtFinals, txtFinalGrade
            })
            {
                if (field != null)
                    field.Text = string.Empty;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
