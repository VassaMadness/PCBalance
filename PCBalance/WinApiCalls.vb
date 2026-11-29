Imports System
Imports System.Runtime.InteropServices
Imports System.Security

Namespace TimerT
	Public Module WinApiCalls
		Private Declare Function NtQueryTimerResolution Lib "ntdll.dll" (<System.Runtime.InteropServices.OutAttribute()> ByRef MinimumResolution As UInteger, <System.Runtime.InteropServices.OutAttribute()> ByRef MaximumResolution As UInteger, <System.Runtime.InteropServices.OutAttribute()> ByRef ActualResolution As UInteger) As PCBalance.TimerTL.NtStatus

		Private Declare Function NtSetTimerResolution Lib "ntdll.dll" (DesiredResolution As UInteger, SetResolution As Boolean, ByRef CurrentResolution As UInteger) As PCBalance.TimerTL.NtStatus
		Public Function QueryTimerResolution() As PCBalance.TimerNameSpace.TimerPeriod
			Dim result As PCBalance.TimerNameSpace.TimerPeriod = Nothing
			WinApiCalls.NtQueryTimerResolution(result.PeriodMin, result.PeriodMax, result.PeriodCurrent)
			Return result
		End Function
		Public Function SetTimerResolution(timerResolutionIn100nsUnits As UInteger, Optional doSet As Boolean = True) As ULong
			Dim num As UInteger = 0UI
			WinApiCalls.NtSetTimerResolution(timerResolutionIn100nsUnits, doSet, num)
			Return CULng(num)
		End Function

		<SuppressUnmanagedCodeSecurity()>
		Public Declare Function TimeBeginPeriod Lib "winmm.dll" Alias "timeBeginPeriod" (uMilliseconds As UInteger) As UInteger

		<SuppressUnmanagedCodeSecurity()>
		Public Declare Function TimeEndPeriod Lib "winmm.dll" Alias "timeEndPeriod" (uMilliseconds As UInteger) As UInteger
	End Module
End Namespace
