
using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static Microsoft.ML.DataOperationsCatalog;

namespace SentimentAnalysisUI
{
    public partial class Form1 : Form
    {
        private MLContext mlContext;
        private ITransformer model;
        private PredictionEngine<SentimentData, SentimentPrediction> predictionEngine;

        // Shared paths
        private string modelPath = @"C:\SentimentData\sentimentModel.zip";
        private string dataPath = @"C:\SentimentData\yelp_labelled.txt";

        public Form1()
        {
            InitializeComponent();
            mlContext = new MLContext();
            LoadModel();
            cmbCorrectLabel.Items.AddRange(new string[] { "Positive", "Negative" });
            btnPredict.Enabled = false;
        }

        private void LoadModel()
        {
            DataViewSchema modelSchema;
            model = mlContext.Model.Load(modelPath, out modelSchema);
            predictionEngine = mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(model);
        }

        private void txtReview_TextChanged(object sender, EventArgs e)
        {
            btnPredict.Enabled = !string.IsNullOrWhiteSpace(txtReview.Text);
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            var input = new SentimentData { SentimentText = txtReview.Text };
            var prediction = predictionEngine.Predict(input);

            lblPrediction.Text = $"Prediction: {(prediction.PredictedLabel ? "Positive" : "Negative")}";
            lblProbability.Text = $"Probability: {prediction.Probability:P2}";
        }

        private void btnRetrain_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReview.Text) || cmbCorrectLabel.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter a review and select correct sentiment.");
                return;
            }

            try
            {
                bool label = cmbCorrectLabel.SelectedItem.ToString() == "Positive";

                // Sanitize input
                var cleanText = txtReview.Text.Replace("\t", " ").Replace(Environment.NewLine, " ");
                File.AppendAllText(dataPath, $"{cleanText}\t{(label ? 1 : 0)}{Environment.NewLine}");

                // Clean dataset before training
                var lines = File.ReadAllLines(dataPath)
                                .Where(line => !string.IsNullOrWhiteSpace(line) && line.Split('\t').Length == 2)
                                .ToList();
                File.WriteAllLines(dataPath, lines);

                var splitData = LoadData();
                var newModel = BuildAndTrainModel(splitData.TrainSet);
                var metrics = mlContext.BinaryClassification.Evaluate(newModel.Transform(splitData.TestSet), "Label");

                mlContext.Model.Save(newModel, splitData.TrainSet.Schema, modelPath);
                LoadModel();

                MessageBox.Show($"✅ Model retrained!\nAccuracy: {metrics.Accuracy:P2}\nAUC: {metrics.AreaUnderRocCurve:P2}\nF1 Score: {metrics.F1Score:P2}\nPrecision: {metrics.PositivePrecision:P2}\nRecall: {metrics.PositiveRecall:P2}");

                txtReview.Clear();
                cmbCorrectLabel.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during retraining: {ex.Message}");
            }
        }

        private TrainTestData LoadData()
        {
            var textLoader = mlContext.Data.CreateTextLoader(new TextLoader.Options
            {
                Separators = new[] { '\t' },
                HasHeader = false,
                Columns = new[]
                {
                    new TextLoader.Column("SentimentText", DataKind.String, 0),
                    new TextLoader.Column("Label", DataKind.Boolean, 1)
                }
            });

            var dataView = textLoader.Load(dataPath);
            return mlContext.Data.TrainTestSplit(dataView, testFraction: 0.05);
        }

        private ITransformer BuildAndTrainModel(IDataView trainSet)
        {
            var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.SentimentText))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                    labelColumnName: "Label", featureColumnName: "Features"));
            return pipeline.Fit(trainSet);
        }

        // Empty handlers to avoid designer errors
        private void lblPrediction_Click(object sender, EventArgs e) { }
        private void lblProbability_Click(object sender, EventArgs e) { }
        private void cmbCorrectLabel_SelectedIndexChanged(object sender, EventArgs e) { }
    }

    public class SentimentData
    {
        [LoadColumn(0)]
        public string SentimentText { get; set; }

        [LoadColumn(1)]
        public bool Label { get; set; }
    }

    public class SentimentPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedLabel { get; set; }
        public float Probability { get; set; }
        public float Score { get; set; }
    }
}
