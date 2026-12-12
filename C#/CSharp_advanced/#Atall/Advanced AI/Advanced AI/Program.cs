using Microsoft.ML;
using Microsoft.ML.Data;
using System;

namespace Advanced_AI
{
    public class InputData
    {
        public string Text { get; set; }
    }

    public class OutputData
    {
        public bool IsPositive { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Створення контексту ML.NET
            var context = new MLContext();

            // Приклад даних
            var data = new[] {
                new InputData { Text = "I love this!" },
                new InputData { Text = "This is terrible" },
                new InputData { Text = "Amazing experience!" },
                new InputData { Text = "I hate this!" }
            };

            // Завантажуємо дані
            var trainData = context.Data.LoadFromEnumerable(data);

            // Пайплайн для текстової класифікації
            var pipeline = context.Transforms.Text.FeaturizeText("Features", nameof(InputData.Text))
                .Append(context.BinaryClassification.Trainers.AveragedPerceptron(labelColumnName: nameof(OutputData.IsPositive), featureColumnName: "Features"));

            // Навчання моделі
            var model = pipeline.Fit(trainData);

            // Створення PredictionEngine
            var predictionEngine = context.Model.CreatePredictionEngine<InputData, OutputData>(model);

            // Тестування передбачення
            var prediction1 = predictionEngine.Predict(new InputData { Text = "I love it!" });
            Console.WriteLine($"Predicted outcome for 'I love it!': {(prediction1.IsPositive ? "Positive" : "Negative")}");

            var prediction2 = predictionEngine.Predict(new InputData { Text = "I hate it!" });
            Console.WriteLine($"Predicted outcome for 'I hate it!': {(prediction2.IsPositive ? "Positive" : "Negative")}");
        }
    }
}
