$ErrorActionPreference='Stop'
$files=@('Remote.cs','Compatibility.cs','RuntimeRules.cs','Bridge.cs','GrowthTests.cs')
if(Test-Path -LiteralPath (Join-Path $PSScriptRoot 'Growth.cs')){$files+='Growth.cs'}
$files+=@(& (Join-Path $PSScriptRoot 'ItemSources.ps1'))
Add-Type -Path @($files|ForEach-Object {Join-Path $PSScriptRoot $_}) -ReferencedAssemblies @('System.dll','System.Core.dll')
exit ([GrowthTests]::Main())
