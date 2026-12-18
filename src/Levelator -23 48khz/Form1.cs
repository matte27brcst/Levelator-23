using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Levelator__23_48khz // Metti il nome esatto del tuo namespace
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Aggancio di sicurezza dell'evento per il pulsante Sfoglia
            if (btnBrowseFolder != null)
                btnBrowseFolder.Click += btnBrowseFolder_Click;

            if (Controls.ContainsKey("button1"))
                Controls["button1"].Click += button1_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (lblStatus != null)
                lblStatus.ForeColor = Color.Green;

            // Inizializza la selezione del formato su WAV se non impostata
            InizializzaMenuFormato();
        }

        private void InizializzaMenuFormato()
        {
            ComboBox cb = cmbFormat;
            if (cb == null && Controls.ContainsKey("comboBox1"))
            {
                cb = Controls["comboBox1"] as ComboBox;
            }

            if (cb != null)
            {
                if (cb.Items.Count == 0)
                {
                    cb.Items.Add("WAV");
                    cb.Items.Add("MP3");
                }
                if (cb.SelectedIndex == -1)
                {
                    cb.SelectedIndex = 0; // Seleziona WAV di default
                }
            }
        }

        // Metodi per evitare errori di doppio clic nel Designer
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        // EVENTO: Cambio spunta CheckBox
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            GestisciAbilitazioneCartella((sender as CheckBox)?.Checked ?? false);
        }

        private void chkCustomFolder_CheckedChanged(object sender, EventArgs e)
        {
            GestisciAbilitazioneCartella((sender as CheckBox)?.Checked ?? false);
        }

        private void GestisciAbilitazioneCartella(bool attiva)
        {
            if (txtCustomFolder != null) txtCustomFolder.Enabled = attiva;
            if (Controls.ContainsKey("textBox1")) Controls["textBox1"].Enabled = attiva;

            if (btnBrowseFolder != null) btnBrowseFolder.Enabled = attiva;
            if (Controls.ContainsKey("button1")) Controls["button1"].Enabled = attiva;
        }

        // EVENTO: Clic su Sfoglia
        private void button1_Click(object sender, EventArgs e) => SelezionaCartella();
        private void btnBrowseFolder_Click(object sender, EventArgs e) => SelezionaCartella();

        private void SelezionaCartella()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Seleziona la cartella di destinazione per i file normalizzati";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (txtCustomFolder != null) txtCustomFolder.Text = dialog.SelectedPath;
                    if (Controls.ContainsKey("textBox1")) Controls["textBox1"].Text = dialog.SelectedPath;
                }
            }
        }

        // EVENTO: Drag sopra la ListBox
        private void lstFiles_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        // EVENTO: Rilascio file nella ListBox
        private void lstFiles_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            int aggiunti = 0;
            foreach (string file in files)
            {
                if (!lstFiles.Items.Contains(file))
                {
                    lstFiles.Items.Add(file);
                    aggiunti++;
                }
            }

            if (lblStatus != null)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = $"Stato: Caricati {lstFiles.Items.Count} file pronti per l'elaborazione.";
            }
        }

        // EVENTO: Clic sul pulsante AVVIA NORMALIZZAZIONE
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (lstFiles.Items.Count == 0)
            {
                MessageBox.Show("Inserisci almeno un file audio prima di avviare la normalizzazione.", "Nessun file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string percorsoPersonalizzato = OttieniPercorsoPersonalizzato();
            bool usaPersonalizzata = IsCartellaPersonalizzataAttiva();

            if (usaPersonalizzata && string.IsNullOrWhiteSpace(percorsoPersonalizzato))
            {
                MessageBox.Show("Seleziona una cartella di destinazione tramite il pulsante 'Sfoglia...' oppure disattiva l'opzione.", "Cartella mancante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnStart.Enabled = false;
            if (btnClear != null) btnClear.Enabled = false;
            lstFiles.Enabled = false;

            if (lblStatus != null)
            {
                lblStatus.ForeColor = Color.Red;
            }

            int completati = 0;
            int totale = lstFiles.Items.Count;

            for (int i = 0; i < totale; i++)
            {
                string filePath = lstFiles.Items[i].ToString();
                string fileName = Path.GetFileName(filePath);

                if (lblStatus != null)
                {
                    lblStatus.Text = $"Elaborazione [{i + 1}/{totale}]: {fileName}";
                    Application.DoEvents();
                }

                bool successo = ProcessAudioFileLinear(filePath, usaPersonalizzata, percorsoPersonalizzato);
                if (successo) completati++;
            }

            btnStart.Enabled = true;
            if (btnClear != null) btnClear.Enabled = true;
            lstFiles.Enabled = true;

            if (lblStatus != null)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = $"Elaborazione completata con successo! ({completati}/{totale} file)";
            }
        }

        // EVENTO: Clic sul pulsante SVUOTA LISTA
        private void btnClear_Click(object sender, EventArgs e)
        {
            lstFiles.Items.Clear();
            if (lblStatus != null)
            {
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "Stato: Lista svuotata.";
            }
        }

        // Helper per verificare se la spunta cartella personalizzata è attiva
        private bool IsCartellaPersonalizzataAttiva()
        {
            if (chkCustomFolder != null) return chkCustomFolder.Checked;
            if (Controls.ContainsKey("checkBox1")) return ((CheckBox)Controls["checkBox1"]).Checked;
            return false;
        }

        // Helper per leggere il percorso scritto nella TextBox
        private string OttieniPercorsoPersonalizzato()
        {
            if (txtCustomFolder != null && !string.IsNullOrWhiteSpace(txtCustomFolder.Text)) return txtCustomFolder.Text;
            if (Controls.ContainsKey("textBox1")) return Controls["textBox1"].Text;
            return "";
        }

        // Helper per leggere il formato selezionato (WAV o MP3)
        private string OttieniFormatoSelezionato()
        {
            if (cmbFormat != null && cmbFormat.SelectedItem != null)
                return cmbFormat.SelectedItem.ToString();

            if (Controls.ContainsKey("comboBox1"))
            {
                var cb = Controls["comboBox1"] as ComboBox;
                if (cb != null && cb.SelectedItem != null)
                    return cb.SelectedItem.ToString();
            }

            return "WAV"; // Fallback di default
        }

        // METODO: Normalizzazione a 2 passaggi (Lineare - Stile Audition)
        private bool ProcessAudioFileLinear(string inputPath, bool usaPersonalizzata, string cartellaPersonalizzata)
        {
            string targetFolder;

            if (usaPersonalizzata && !string.IsNullOrWhiteSpace(cartellaPersonalizzata))
            {
                targetFolder = cartellaPersonalizzata;
            }
            else
            {
                string baseDirectory = Path.GetDirectoryName(inputPath);
                targetFolder = Path.Combine(baseDirectory, "normlize");
            }

            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            // Determinazione formato ed estensione di output
            string formato = OttieniFormatoSelezionato().ToUpper();
            string estensione = (formato == "MP3") ? ".mp3" : ".wav";

            // Parametri di codifica FFmpeg specifici per formato
            // MP3: 320 kbps CBR @ 48kHz
            // WAV: PCM 16-bit uncompressed @ 48kHz
            string audioCodecArgs = (formato == "MP3")
                ? "-ar 48000 -c:a libmp3lame -b:a 320k"
                : "-ar 48000 -c:a pcm_s16le";

            string fileName = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(targetFolder, fileName + estensione);

            string ffmpegPath = Path.Combine(Application.StartupPath, "ffmpeg.exe");

            if (!File.Exists(ffmpegPath))
            {
                MessageBox.Show("Errore: ffmpeg.exe non trovato nella cartella dell'eseguibile!", "File Mancante", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            try
            {
                // PASSAGGIO 1: Analisi Loudness
                string pass1Args = $"-i \"{inputPath}\" -af \"loudnorm=I=-23:LRA=11:TP=-1.0:print_format=json\" -f null -";

                ProcessStartInfo pass1Info = new ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = pass1Args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true
                };

                string jsonOutput = "";
                using (Process process = Process.Start(pass1Info))
                {
                    jsonOutput = process.StandardError.ReadToEnd();
                    process.WaitForExit();
                }

                string measuredI = ExtractJsonValue(jsonOutput, "input_i");
                string measuredTp = ExtractJsonValue(jsonOutput, "input_tp");
                string measuredLra = ExtractJsonValue(jsonOutput, "input_lra");
                string measuredThresh = ExtractJsonValue(jsonOutput, "input_thresh");
                string targetOffset = ExtractJsonValue(jsonOutput, "target_offset");

                // PASSAGGIO 2: Normalizzazione Lineare con il codec selezionato
                string pass2Args = $"-i \"{inputPath}\" -af \"loudnorm=I=-23:LRA=11:TP=-1.0:measured_I={measuredI}:measured_TP={measuredTp}:measured_LRA={measuredLra}:measured_thresh={measuredThresh}:offset={targetOffset}:linear=true\" {audioCodecArgs} -y \"{outputPath}\"";

                ProcessStartInfo pass2Info = new ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = pass2Args,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(pass2Info))
                {
                    process.WaitForExit();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nell'elaborazione di {fileName}:\n{ex.Message}", "Errore FFmpeg", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string ExtractJsonValue(string jsonText, string key)
        {
            Match match = Regex.Match(jsonText, $"\"{key}\"\\s*:\\s*\"([^\"]+)\"");
            return match.Success ? match.Groups[1].Value : "0";
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }
    }
}