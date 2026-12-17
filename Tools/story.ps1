$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Speech
$root=Join-Path $PSScriptRoot '..\Assets\Resources'
$folder=Join-Path $root 'Story'
[IO.Directory]::CreateDirectory($folder) | Out-Null
$voice=[System.Speech.Synthesis.SpeechSynthesizer]::new()
try {
    $voice.SelectVoice('Microsoft Heami Desktop')
    $voice.Rate=3
    foreach($line in Get-Content -LiteralPath (Join-Path $root 'Story.txt') -Encoding UTF8){
        if(!$line){continue}
        $id,$pitch,$words=$line.Split('|')
        $voice.SetOutputToWaveFile((Join-Path $folder "$id.wav"))
        $voice.Speak($words)
        $voice.SetOutputToNull()
    }
} finally {$voice.Dispose()}
