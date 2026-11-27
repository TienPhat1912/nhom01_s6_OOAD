# Run from the repository root after Start-Demo.ps1 -InitializeOnly in this shell.
param([switch]$Lookup,[switch]$Schedule)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class ClinicUiClick {
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr window,uint message,IntPtr w,IntPtr l);
    [StructLayout(LayoutKind.Sequential)] public struct Point { public int X,Y; }
    [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr window,ref Point point);
    public static void Cell(IntPtr window,int x,int y) {
        var point=new Point {X=x,Y=y};
        ScreenToClient(window,ref point);
        var pos=new IntPtr((point.Y<<16)|(point.X&0xffff));
        PostMessage(window,0x201,new IntPtr(1),pos);
        PostMessage(window,0x202,IntPtr.Zero,pos);
    }
}
'@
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
        if (($Lookup -and $name -eq 'benhnhan1') -or ($Schedule -and $name -eq 'admin')) {
            function AppControl($Id) {
                Find-Element $element::RootElement $tree::Descendants (New-Object Windows.Automation.AndCondition(
                    $byProcess,(New-Object Windows.Automation.PropertyCondition($element::AutomationIdProperty,$Id))))
            }
            function Invoke-AppButton($Id) {
                $control=AppControl $Id
                [void][ClinicUiClick]::PostMessage([IntPtr]$control.Current.NativeWindowHandle,0x00F5,[IntPtr]::Zero,[IntPtr]::Zero)
            }
            function Select-FirstRow {
                $grid=AppControl results
                $deadline=[datetime]::UtcNow.AddSeconds(10)
                do {
                    $pattern=$grid.GetCurrentPattern([Windows.Automation.GridPattern]::Pattern)
                    if ($grid.Current.IsEnabled -and $pattern.Current.RowCount -gt 0) {break}
                    Start-Sleep -Milliseconds 100
                } while ([datetime]::UtcNow -lt $deadline)
                $cell=$pattern.GetItem(0,0)
                $rect=$cell.Current.BoundingRectangle
                [ClinicUiClick]::Cell([IntPtr]$grid.Current.NativeWindowHandle,[int]($rect.X+6),[int]($rect.Y+6))
            }
            if ($Schedule -and $name -eq 'admin') {
                if ($env:CLINICBOOKING_SQLSERVER -notmatch 'ClinicBookingTest') {throw 'Cần database kiểm thử.'}
                Invoke-AppButton schedule
                $null=AppControl preview
                Start-Sleep -Milliseconds 500
                Invoke-AppButton preview
                $null=AppControl proposal
                Invoke-AppButton confirm
                $deadline=[datetime]::UtcNow.AddSeconds(12)
                do {
                    $message=(AppControl status).Current.Name
                    if ($message -match 'mã|phương án|ph.{1,3}ng .n' -and $message -match '\d') {break}
                    Start-Sleep -Milliseconds 150
                } while ([datetime]::UtcNow -lt $deadline)
                $grid=AppControl results
                if ($grid.GetCurrentPattern([Windows.Automation.GridPattern]::Pattern).Current.RowCount -ne 24) {throw "Cần 24 khung sau khi xác nhận tạo lịch. $message"}
                Write-Output 'UC09/10: Windows preview + confirm, 24 slots OK'
                continue
            }
            Invoke-AppButton specialties
            Select-FirstRow
            Invoke-AppButton select
            $null=AppControl details
            # Each modal page owns its own grid. Select the grid of the active page.
            $active=(AppControl details)
            $hostWindow=[Windows.Automation.TreeWalker]::ControlViewWalker.GetParent($active)
            while ($hostWindow.Current.ControlType -ne [Windows.Automation.ControlType]::Window) {
                $hostWindow=[Windows.Automation.TreeWalker]::ControlViewWalker.GetParent($hostWindow)
            }
            $grid=Control $hostWindow results
            Start-Sleep -Milliseconds 500
            $rect=$grid.GetCurrentPattern([Windows.Automation.GridPattern]::Pattern).GetItem(0,0).Current.BoundingRectangle
            [ClinicUiClick]::Cell([IntPtr]$grid.Current.NativeWindowHandle,[int]($rect.X+6),[int]($rect.Y+6))
            Invoke-AppButton details
            $null=AppControl slots
            Start-Sleep -Milliseconds 300
            Invoke-AppButton slots
            $null=AppControl refresh
            Start-Sleep -Milliseconds 350
            Write-Output 'UC05 -> UC06 -> UC07 -> UC08 OK'
            continue
        }
        $button.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
        $null=Find-Element $element::RootElement $tree::Descendants (New-Object Windows.Automation.AndCondition(
            $byProcess,(New-Object Windows.Automation.PropertyCondition($element::AutomationIdProperty,'username'))))
        Write-Output "$name OK"
    } finally {
        $app.Refresh()
        if (!$app.HasExited) { [void]$app.CloseMainWindow(); if (!$app.WaitForExit(2000)) { $app.Kill() } }
    }
}
