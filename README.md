# Levelator-23

Normalizzatore audio per Windows: porta file **WAV, MP3 e FLAC** al livello standard di **−23 LUFS** e li converte in **WAV 48 kHz 16 bit** oppure **MP3 320 kbps 48 kHz**. Nato per preparare in modo rapido i file destinati all'emissione radio.

App WinForms in C# (.NET Framework 4.7.2) con **FFmpeg incluso** nel pacchetto: nessuna installazione richiesta.

Pagina del progetto: **https://matte27brcst.github.io/Levelator-23/**

## Funzioni

- Normalizzazione a due passaggi con `loudnorm`: prima misura, poi regolazione lineare.
- Target **−23 LUFS**, true peak −1 dBTP, LRA 11.
- Ingresso: WAV, MP3, FLAC (trascinamento nella finestra).
- Uscita: WAV PCM 16 bit 48 kHz (predefinito) oppure MP3 320 kbps CBR 48 kHz.
- Cartella di destinazione: sottocartella `normlize` nella cartella dei file di origine, con lo stesso nome, oppure cartella personalizzata.
- Elaborazione in serie con stato di avanzamento per ogni file.
- FFmpeg incluso nello ZIP: `ffmpeg.exe` deve stare nella stessa cartella dell'eseguibile.

## Download

Scarica **[`release/levelator-23-v2.zip`](release/levelator-23-v2.zip)** (40 MB):

| File | Contenuto |
| --- | --- |
| `Levelator -23lufs.exe` | Programma (Windows) |
| `ffmpeg.exe` | Motore di conversione e normalizzazione |
| `info programma.txt` | Istruzioni rapide |

Requisiti: Windows 10/11, .NET Framework 4.7.2.

## Come funziona

1. Trascina i file audio nella finestra principale.
2. Scegli il formato di uscita: **WAV** (predefinito) o **MP3**.
3. Premi **AVVIA NORMALIZZAZIONE**. I file normalizzati vengono creati nella sottocartella `normlize` della cartella di origine, con lo stesso nome.
4. Se vuoi, attiva la cartella di destinazione personalizzata e scegli una destinazione diversa.

Le versioni precedenti con target −16 LUFS non sono distribuite in questo repository.

## Sorgenti e build

Il progetto è pronto per Visual Studio 2022 con .NET Framework 4.7.2.

```
src/
├─ Levelator -23 48khz.slnx
└─ Levelator -23 48khz/
   ├─ Form1.cs                  logica di normalizzazione e chiamate a FFmpeg
   ├─ Form1.Designer.cs         interfaccia WinForms
   ├─ Program.cs
   ├─ App.config
   ├─ icon-levelator.ico
   └─ Properties/
```

Compilazione:

1. Apri `src/Levelator -23 48khz.slnx` (oppure `Levelator -23 48khz.csproj`) in Visual Studio 2022.
2. Compila in configurazione **Release**: l'eseguibile viene creato in `bin\Release\Levelator -23lufs.exe`.
3. Copia `ffmpeg.exe` accanto all'eseguibile, oppure usa direttamente lo ZIP in `release/`.

Comando FFmpeg usato:

```
-pass 1: loudnorm=I=-23:LRA=11:TP=-1.0:print_format=json
-pass 2: loudnorm=I=-23:LRA=11:TP=-1.0:measured_I=...:measured_TP=...:measured_LRA=...:measured_thresh=...:offset=...:linear=true
         WAV: -ar 48000 -c:a pcm_s16le
         MP3: -ar 48000 -c:a libmp3lame -b:a 320k
```

## Struttura del repository

```
Levelator-23/
├─ src/        sorgenti C# (WinForms, .NET Framework 4.7.2)
├─ release/    pacchetto compilato: levelator-23-v2.zip
└─ docs/       pagina del progetto (GitHub Pages)
```

## Link

- Sito: [realevirtuale.it](https://realevirtuale.it/software.html#levelator)
- Autore: Matteo Rossi — RealeVirtuale
- Repository: https://github.com/matte27brcst/Levelator-23
