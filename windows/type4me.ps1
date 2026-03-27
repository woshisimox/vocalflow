Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

$form = New-Object System.Windows.Forms.Form
$form.Text = "Type4Me for Windows"
$form.Size = New-Object System.Drawing.Size(640, 480)
$form.StartPosition = "CenterScreen"
$form.Topmost = $true

$lblText = New-Object System.Windows.Forms.Label
$lblText.Text = "Text to type"
$lblText.Location = New-Object System.Drawing.Point(16, 16)
$lblText.AutoSize = $true
$form.Controls.Add($lblText)

$txtInput = New-Object System.Windows.Forms.TextBox
$txtInput.Location = New-Object System.Drawing.Point(16, 40)
$txtInput.Size = New-Object System.Drawing.Size(592, 260)
$txtInput.Multiline = $true
$txtInput.ScrollBars = "Vertical"
$form.Controls.Add($txtInput)

$lblCps = New-Object System.Windows.Forms.Label
$lblCps.Text = "Chars/sec"
$lblCps.Location = New-Object System.Drawing.Point(16, 316)
$lblCps.AutoSize = $true
$form.Controls.Add($lblCps)

$numCps = New-Object System.Windows.Forms.NumericUpDown
$numCps.Location = New-Object System.Drawing.Point(88, 312)
$numCps.Minimum = 1
$numCps.Maximum = 50
$numCps.Value = 10
$form.Controls.Add($numCps)

$lblJitter = New-Object System.Windows.Forms.Label
$lblJitter.Text = "Jitter (ms)"
$lblJitter.Location = New-Object System.Drawing.Point(200, 316)
$lblJitter.AutoSize = $true
$form.Controls.Add($lblJitter)

$numJitter = New-Object System.Windows.Forms.NumericUpDown
$numJitter.Location = New-Object System.Drawing.Point(276, 312)
$numJitter.Minimum = 0
$numJitter.Maximum = 500
$numJitter.Value = 40
$form.Controls.Add($numJitter)

$btnStart = New-Object System.Windows.Forms.Button
$btnStart.Text = "Start (3s countdown)"
$btnStart.Location = New-Object System.Drawing.Point(16, 352)
$btnStart.Size = New-Object System.Drawing.Size(180, 32)
$form.Controls.Add($btnStart)

$btnStop = New-Object System.Windows.Forms.Button
$btnStop.Text = "Stop"
$btnStop.Location = New-Object System.Drawing.Point(208, 352)
$btnStop.Size = New-Object System.Drawing.Size(88, 32)
$btnStop.Enabled = $false
$form.Controls.Add($btnStop)

$lblStatus = New-Object System.Windows.Forms.Label
$lblStatus.Text = "Ready"
$lblStatus.Location = New-Object System.Drawing.Point(16, 400)
$lblStatus.Size = New-Object System.Drawing.Size(592, 40)
$form.Controls.Add($lblStatus)

$state = [PSCustomObject]@{
    Running = $false
    StopRequested = $false
}

function Escape-SendKeysChar {
    param([char]$ch)

    switch ($ch) {
        '+' { return '{+}' }
        '^' { return '{^}' }
        '%' { return '{%}' }
        '~' { return '{~}' }
        '(' { return '{(}' }
        ')' { return '{)}' }
        '{' { return '{{}' }
        '}' { return '{}}' }
        '[' { return '{[}' }
        ']' { return '{]}' }
        "`r" { return '' }
        "`n" { return '{ENTER}' }
        "`t" { return '{TAB}' }
        default { return [string]$ch }
    }
}

$btnStart.Add_Click({
    if ($state.Running) { return }

    $text = $txtInput.Text
    if ([string]::IsNullOrWhiteSpace($text)) {
        [System.Windows.Forms.MessageBox]::Show("Please enter text first.", "Type4Me") | Out-Null
        return
    }

    $state.Running = $true
    $state.StopRequested = $false
    $btnStart.Enabled = $false
    $btnStop.Enabled = $true

    for ($i = 3; $i -ge 1; $i--) {
        $lblStatus.Text = "Switch to target app... starting in $i"
        $form.Refresh()
        Start-Sleep -Seconds 1
    }

    $cps = [double]$numCps.Value
    $baseDelayMs = [int](1000 / $cps)
    $jitter = [int]$numJitter.Value
    $typed = 0

    foreach ($ch in $text.ToCharArray()) {
        if ($state.StopRequested) { break }

        $key = Escape-SendKeysChar $ch
        if ($key -ne '') {
            [System.Windows.Forms.SendKeys]::SendWait($key)
            $typed++
        }

        $extra = 0
        if ($jitter -gt 0) {
            $extra = Get-Random -Minimum (-1 * $jitter) -Maximum ($jitter + 1)
        }

        $delay = [Math]::Max(1, $baseDelayMs + $extra)
        Start-Sleep -Milliseconds $delay
        $lblStatus.Text = "Typing... $typed / $($text.Length)"
        $form.Refresh()
    }

    if ($state.StopRequested) {
        $lblStatus.Text = "Stopped by user"
    } else {
        $lblStatus.Text = "Done. Typed $typed characters"
    }

    $state.Running = $false
    $btnStart.Enabled = $true
    $btnStop.Enabled = $false
})

$btnStop.Add_Click({
    $state.StopRequested = $true
})

$form.Add_FormClosing({
    $state.StopRequested = $true
})

[void]$form.ShowDialog()
