using CSharp_DiffCompare.Extractors;
using CSharp_DiffCompare.IO;
using CSharp_DiffCompare.Models;
using CSharp_DiffCompare.Services;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace CSharp_DiffCompare
{
    public partial class MainWindow : Window
    {
        private string? _latestHtml;
        private ComparisonResult? _latestResult;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BrowseA_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "All supported|*.docx;*.xlsx;*.txt;*.csv;*.pdf|Word (*.docx)|*.docx|Excel (*.xlsx)|*.xlsx|Text (*.txt)|*.txt|CSV (*.csv)|*.csv|PDF (*.pdf)|*.pdf|All files|*.*"
            };
            if (ofd.ShowDialog() == true)
            {
                TxtFileA.Text = ofd.FileName;
                TxtUrlA.Text = "";
            }
        }

        private void BrowseB_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "All supported|*.docx;*.xlsx;*.txt;*.csv;*.pdf|Word (*.docx)|*.docx|Excel (*.xlsx)|*.xlsx|Text (*.txt)|*.txt|CSV (*.csv)|*.csv|PDF (*.pdf)|*.pdf|All files|*.*"
            };
            if (ofd.ShowDialog() == true)
            {
                TxtFileB.Text = ofd.FileName;
                TxtUrlB.Text = "";
            }
        }

        private async void BtnCompare_Click(object sender, RoutedEventArgs e)
        {
            BtnCompare.IsEnabled = false;
            BtnSave.IsEnabled = false;
            Progress.Value = 0;
            StatusText.Text = "Starting...";

            try
            {
                var cts = new CancellationTokenSource();
                var progress = new Progress<int>(p => Progress.Value = p);

                var sw = Stopwatch.StartNew();
                var startedAt = DateTime.Now;

                // Load inputs (download if URL, else use local path)
                StatusText.Text = "Loading input A...";
                var pathA = await FileLoader.GetLocalPathAsync(TxtFileA.Text.Trim(), TxtUrlA.Text.Trim(), progress, 10, cts.Token);

                StatusText.Text = "Loading input B...";
                var pathB = await FileLoader.GetLocalPathAsync(TxtFileB.Text.Trim(), TxtUrlB.Text.Trim(), progress, 20, cts.Token);

                // Validate same extension/type
                var extA = Path.GetExtension(pathA).ToLowerInvariant();
                var extB = Path.GetExtension(pathB).ToLowerInvariant();
                if (extA != extB)
                    throw new InvalidOperationException($"The two inputs must have the SAME file extension. You chose '{extA}' and '{extB}'.");

                // Extract text
                StatusText.Text = "Extracting text...";
                progress.Report(30);
                var extractor = ExtractorFactory.Create(extA);
                var textA = await extractor.ExtractTextAsync(pathA, cts.Token);
                progress.Report(45);
                var textB = await extractor.ExtractTextAsync(pathB, cts.Token);
                progress.Report(60);

                // Diff
                StatusText.Text = "Computing differences...";
                var diffService = new DiffService();
                var diff = diffService.BuildSideBySide(textA, textB);

                // Build report
                StatusText.Text = "Building HTML...";
                var finishedAt = DateTime.Now;
                sw.Stop();
                var result = new ComparisonResult
                {
                    StartedAt = startedAt,
                    FinishedAt = finishedAt,
                    Duration = sw.Elapsed,
                    HasDifferences = diffService.HasDifferences(diff),
                    Summary = diffService.Summarize(diff),
                    Html = ReportGenerator.BuildHtmlReport(diff, startedAt, sw.Elapsed)
                };

                _latestResult = result;
                _latestHtml = result.Html;

                // Show in browser
                var tempPath = Path.Combine(Path.GetTempPath(), $"diff_{Guid.NewGuid():N}.html");
                await File.WriteAllTextAsync(tempPath, _latestHtml);
                Browser.Navigate(new Uri(tempPath));

                Progress.Value = 100;
                StatusText.Text = result.HasDifferences ? "Done: differences found." : "Done: no differences.";

                // Popup notification
                MessageBox.Show(result.HasDifferences
                    ? "Comparison complete. Differences were found."
                    : "Comparison complete. No differences were found.",
                    "Compare Complete", MessageBoxButton.OK, MessageBoxImage.Information);

                BtnSave.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "Error.";
            }
            finally
            {
                BtnCompare.IsEnabled = true;
            }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_latestHtml is null || _latestResult is null)
            {
                MessageBox.Show("Nothing to save yet. Run a comparison first.", "Save Report", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            var sfd = new SaveFileDialog
            {
                Filter = "HTML Report (*.html)|*.html",
                FileName = $"DiffReport_{DateTime.Now:yyyyMMdd_HHmmss}.html"
            };
            if (sfd.ShowDialog() == true)
            {
                await File.WriteAllTextAsync(sfd.FileName, _latestHtml);
                MessageBox.Show("Report saved.", "Save Report", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
