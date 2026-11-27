# Run from the repository root after Start-Demo.ps1 -InitializeOnly in this shell.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
$element=[Windows.Automation.AutomationElement]
$tree=[Windows.Automation.TreeScope]
function Find-Element($Root,$Scope,$Condition) {
    $deadline=[datetime]::UtcNow.AddSeconds(12)
    do {
        $found=$Root.FindFirst($Scope,$Condition)
        if ($null -ne $found) {return $found}
        Start-Sleep -Milliseconds 150
    } while ([datetime]::UtcNow -lt $deadline)
    throw 'Không tìm thấy control WinForms trong thời hạn.'
}
function Control($Window,$Id) {
    $condition=New-Object Windows.Automation.PropertyCondition($element::AutomationIdProperty,$Id)
    Find-Element $Window $tree::Descendants $condition
}
function Enter-Value($Window,$Id,$Value) {
    (Control $Window $Id).GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue($Value)
}
function Click-Button($Window,$Id) {
    (Control $Window $Id).GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
}
foreach ($name in 'admin','benhnhan1','nhanvien','bacsi1') {
    $app=Start-Process ./src/ClinicBooking.WinForms/bin/Debug/net9.0-windows/ClinicBooking.WinForms.exe -PassThru
    try {
        $byProcess=New-Object Windows.Automation.PropertyCondition($element::ProcessIdProperty,$app.Id)
        $window=Find-Element $element::RootElement $tree::Children $byProcess
        Enter-Value $window username $name
        Enter-Value $window password $env:CLINICBOOKING_DEMO_PASSWORD
        Click-Button $window submit
        $button=Find-Element $element::RootElement $tree::Descendants (New-Object Windows.Automation.AndCondition(
            $byProcess,(New-Object Windows.Automation.PropertyCondition($element::AutomationIdProperty,'logout'))))
        $button.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
        $null=Find-Element $element::RootElement $tree::Descendants (New-Object Windows.Automation.AndCondition(
            $byProcess,(New-Object Windows.Automation.PropertyCondition($element::AutomationIdProperty,'username'))))
        Write-Output "$name OK"
    } finally {
        $app.Refresh()
        if (!$app.HasExited) { [void]$app.CloseMainWindow(); if (!$app.WaitForExit(2000)) { $app.Kill() } }
    }
}
