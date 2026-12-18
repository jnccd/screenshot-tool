using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;
using System.Net;
using System.IO;

namespace ScreenshotTool
{
    public partial class TextRecognitionView : Form
    {
        //readonly GoogleTranslator translator = new GoogleTranslator();
        /// <summary>
        /// The trained languages ship next to the exe. Resolving them against the exe folder
        /// instead of the working directory keeps text recognition working no matter where the
        /// tool was started from - a shortcut with a different "start in" made the language
        /// list empty and every recognition fail with "given parameters".
        /// </summary>
        static string TessdataPath()
        {
            string besideExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
            if (Directory.Exists(besideExe))
                return besideExe;

            string working = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "tessdata"));
            if (Directory.Exists(working))
                return working;

            return besideExe;
        }

        public TextRecognitionView()
        {
            InitializeComponent();
            // the window icon is embedded once in the exe instead of inside every form resource
            Icon = Program.AppIcon == null ? null : (Icon)Program.AppIcon.Clone();
        }

        public void UpdateReadings()
        {
            try
            {
                string dataPath = TessdataPath();
                if (!Directory.Exists(dataPath))
                {
                    tOutText.Text = $"tessdata folder not found next to the exe{Environment.NewLine}" +
                                    $"({dataPath}){Environment.NewLine}" +
                                    "Text recognition needs the traineddata files that ship with the tool.";
                    lConf.Text = "Confidence: x";
                    return;
                }
                using var engine = new TesseractEngine(dataPath, cLang.Text, EngineMode.Default);
                using var img = Pix.LoadFromFile(Program.mainForm.CurrentScreenshot.Path);
                using var page = engine.Process(img);
                using var iter = page.GetIterator();

                string text = page.GetText().Replace("\n", "\r\n");
                string conf = page.GetMeanConfidence().ToString();

                if (cLang.Text.StartsWith("chi"))
                    text = text.Replace(" ", "");

                tOutText.Text = text;
                lConf.Text = $"Confidence: {conf}";
            }
            catch
            {
                tOutText.Text = "Error reading the images text with the given parameters!";
                lConf.Text = $"Confidence: x";
            }
        }

        // Events
        private void TextRecognitionView_Load(object sender, EventArgs e)
        {
            // The language list has to exist before the first recognition runs, otherwise the
            // engine is created with an empty language name and fails immediately.
            // Fill combobox options
            string tessFilePattern = "*.traineddata";
            cLang.Items.AddRange(
                new DirectoryInfo(TessdataPath()).
                GetFiles(tessFilePattern).
                    Select(x => x.ToString().Remove(x.ToString().Length - tessFilePattern.Length + 1)).
                    ToArray());

            UpdateReadings();
        }

        private void bTranslate_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    throw new NotImplementedException();

            //    Language from = string.IsNullOrWhiteSpace(tSourceLang.Text) || tSourceLang.Text == "Auto" ? Language.Auto : GoogleTranslator.GetLanguageByName(tSourceLang.Text);
            //    Language to = GoogleTranslator.GetLanguageByName(tTargetLang.Text);

            //    TranslationResult result = translator.TranslateLiteAsync(tOutText.Text, from, to).Result;

            //    tTranslate.Text = result.MergedTranslation;
            //}
            //catch
            //{
            //    tTranslate.Text = "Error translating the text with the given parameters!";
            //}
        }

        private void TextRecognitionView_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.mainForm.SetModeToNone();
        }

        private void bSearch_Click(object sender, EventArgs e)
        {
            Process.Start($"https://www.google.de/search?q={WebUtility.UrlEncode(tOutText.SelectedText)}");
        }

        private void cLang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                UpdateReadings();
            }
        }

        private void cLang_SelectionChangeCommitted(object sender, EventArgs e)
        {
            UpdateReadings();
        }

        private void bTranslateBrowser_Click(object sender, EventArgs e)
        {
            Process.Start($"https://translate.google.de/?sl=auto&tl=en&text={WebUtility.UrlEncode(tOutText.SelectedText)}&op=translate");
        }
    }
}
