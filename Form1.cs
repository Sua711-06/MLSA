using System.Text;

namespace ATA3 {
    public partial class Form1: Form {
        private string? _lastInputText;
        private int _lastPredictedLabelIndex; // 1=Positive, 0=Negative

        public Form1() {
            InitializeComponent();
        }

        private void SubmitBtn_Click(object sender, EventArgs e) {
            CorrectLbl.Visible = true;
            YesBtn.Visible = true;
            YesBtn.Enabled = true;
            NoBtn.Visible = true;
            NoBtn.Enabled = true;
            ThanksMsg.Visible = false;

            var inputText = InputTxtBox.Text?.Trim();

            if(string.IsNullOrWhiteSpace(inputText)) {
                OutputBox.Text = "Please enter text.";
                return;
            }

            try {
                var input = new SentimentAnalysis.ModelInput {
                    Col0 = inputText
                };

                var ranked = SentimentAnalysis.PredictAllLabels(input).ToList();

                var top = ranked.First();
                var predictedLabelIndex = int.Parse(top.Key);
                var predictedName = predictedLabelIndex == 1 ? "Positive" : "Negative";

                _lastInputText = inputText;
                _lastPredictedLabelIndex = predictedLabelIndex;

                var scores = ranked.Select(kv => (double) kv.Value).ToArray();
                var max = scores.Max();
                var exp = scores.Select(s => Math.Exp(s - max)).ToArray();
                var sumExp = exp.Sum();
                var probs = exp.Select(e => e / sumExp).ToArray();
                var certaintyPct = probs[0] * 100.0;

                var nl = Environment.NewLine;
                OutputBox.Text =
                    $"Review: '{inputText}'{nl}" +
                    $"Sentiment: {predictedName}{nl}" +
                    $"Certainty: ~{certaintyPct:0}%";
            } catch(FileNotFoundException) {
                OutputBox.Text = "Model file not found. Ensure SentimentAnalysis.mlnet is present next to the executable.";
            } catch(Exception ex) {
                OutputBox.Text = $"Prediction failed: {ex.Message}";
            }
        }

        private void Form1_Load(object sender, EventArgs e) {

        }

        private void YesBtn_Click(object sender, EventArgs e) {
            YesBtn.Enabled = false;
            NoBtn.Enabled = false;
            ThanksMsg.Visible = true;

            // Feedback: model was correct -> append the predicted label.
            AppendFeedbackAndRetrain(_lastInputText, _lastPredictedLabelIndex);
        }

        private void NoBtn_Click(object sender, EventArgs e) {
            YesBtn.Enabled = false;
            NoBtn.Enabled = false;
            ThanksMsg.Visible = true;

            // Feedback: model was incorrect -> append the opposite label.
            var correctedLabel = _lastPredictedLabelIndex == 1 ? 0 : 1;
            AppendFeedbackAndRetrain(_lastInputText, correctedLabel);
        }

        private void AppendFeedbackAndRetrain(string? text, int labelIndex) {
            try {
                if (string.IsNullOrWhiteSpace(text)) {
                    return;
                }

                // ML.NET training file expects: text<TAB>label
                // label is a float in the training schema (0/1).
                var line = $"{text}\t{labelIndex}";

                // Ensure training data file directory exists.
                var path = SentimentAnalysis.RetrainFilePath;
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) {
                    Directory.CreateDirectory(dir);
                }

                // Append feedback
                File.AppendAllText(path, line + Environment.NewLine, Encoding.UTF8);

                // Retrain and save over the existing model file
                // Keep the same model path used by consumption.
                var modelPath = Path.GetFullPath("SentimentAnalysis.mlnet");
                SentimentAnalysis.Train(modelPath, path, SentimentAnalysis.RetrainSeparatorChar, SentimentAnalysis.RetrainHasHeader, SentimentAnalysis.RetrainAllowQuoting);

                // Hot-reload the prediction engine to use the updated model immediately
                SentimentAnalysis.ReloadModel();

                // Optional: brief confirmation in UI
                OutputBox.Text += Environment.NewLine + "Model updated with your feedback.";
            } catch (Exception ex) {
                OutputBox.Text += Environment.NewLine + $"Feedback update failed: {ex.Message}";
            }
        }
    }
}
