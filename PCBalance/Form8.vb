Imports System.Xml
Imports System.Xml.Linq
Imports System.Core
Imports System.Runtime.InteropServices
Imports System.Linq
Imports System.IO
Imports Microsoft.Win32
Imports System.Threading.Tasks
Imports PCBalance.TimerT

#Region "Commentary"
'- Español -
'Este programa es una "DEMO" su funcion es un cleaner invertido y suspender para evitar generar mas basura en ram.
'Aun existen fallos y no es la version final, es una DEMO "re-made", modificada en 2026 poco, reparacion de errores tipicos simples.
'Dejo el codigo con errores y correcciones y algunos comentarios de cosas que cambie y lo explico acontinuacion.
'No se esperan actualizaciones mas que el autoguardado que deje pendiente. en el futuro existira una version todo en uno mucho mas potente.

'Cambios: 
'.NET Minimo - (Antes: .NET 3.5 | Ahora .NET 4.5)
'32/64 bits - (No filtraba la version y el metodo era muy vago no era tan seguro)
'Refresh - (Duplicaba los manejadores al reiniciar la APP) y borraba ListBox3
'Al cerrar - (Lo congelado queda congelado)
'No se Auto Excluia
'NumericUpDown2 - Se crasheaba por no tener limite de "1"
'Limpieza de RAM - Ya no se usa FMem, ni escribe el PID en textbox ni recorre los procesos en el hilo de la interfaz. | Ahora es Async con "Procesar"
'Búsqueda de procesos - Antes: FindString para obtener "nombre impreciso" y Ahora: HashSet para obtener "nombre exacto"
'Congelado: Antes era fuerza bruta total aunque no tuviera acceso lo hacia, ahora revisa si tiene acceso y pregunta, Se agrego un Checkbox desactiva Freeze hasta ser "ON" activado.
#End Region

Public Class Form8

    'Dim excludedProcesses As String() = {"explorer", "audiodg", "System", "Idle", "csrss", "dwm", "winlogon", "services", "conhost", "smss", "lsm", "cmd", "lsass"}
    'Dim excludedProcesses As New List(Of String) From {"explorer", "audiodg", "System", "Idle", "csrss", "dwm", "winlogon", "services", "conhost", "smss", "lsm", "cmd", "lsass"}
    'Dim excludedProcesses = TextBox1.Text
    'Dim excludedProcesses As List(Of String) = ListBox4.Items.Cast(Of String)().ToList()
    Dim excludedProcesses As List(Of String)

    <DllImport("KERNEL32.DLL", EntryPoint:=
      "SetProcessWorkingSetSize", SetLastError:=True,
      CallingConvention:=CallingConvention.StdCall)>
    Friend Shared Function SetProcessWorkingSetSize32Bit _
      (ByVal pProcess As IntPtr, ByVal dwMinimumWorkingSetSize _
      As Integer, ByVal dwMaximumWorkingSetSize As Integer) _
      As Boolean
    End Function

    <DllImport("KERNEL32.DLL", EntryPoint:=
      "SetProcessWorkingSetSize", SetLastError:=True,
      CallingConvention:=CallingConvention.StdCall)>
    Friend Shared Function SetProcessWorkingSetSize64Bit _
      (ByVal pProcess As IntPtr, ByVal dwMinimumWorkingSetSize _
      As Long, ByVal dwMaximumWorkingSetSize As Long) As Boolean
    End Function

    Private Sub FMem(ByRef asd)

        GC.Collect()
        GC.WaitForPendingFinalizers()

        'If Environment.OSVersion.Platform = PlatformID.Win32NT Then

        SetProcessWorkingSetSize32Bit(System.Diagnostics.Process.GetCurrentProcess.Handle, -1, -1)
        SetProcessWorkingSetSize64Bit(System.Diagnostics.Process.GetCurrentProcess.Handle, -1, -1)
        'Dim notepadProcesses() As Process = Process.GetProcessesByName("notepad")
        'For Each process As Process In notepadProcesses
        '        SetProcessWorkingSetSize32Bit(process.Handle, -1, -1)
        '    Next

        ' Dim targetProcessID As Integer = (asd.Length) ' ID del proceso que deseas liberar
        Dim targetProcessID As Integer = Int32.Parse(ListBox3.Items(ListBox3.Items.Count - 1).ToString)
        Dim processes() As Process = Process.GetProcesses()

        For Each process As Process In processes
            If process.Id = targetProcessID Then
                Try
                    SetProcessWorkingSetSize32Bit(process.Handle, -1, -1)
                    SetProcessWorkingSetSize64Bit(process.Handle, -1, -1)
                Catch
                End Try
                Exit For ' Si encuentras el proceso por ID, sal del bucle
            End If
        Next

        'End If
    End Sub

#Region "Suspend / Resume"
    <System.Runtime.InteropServices.DllImportAttribute("kernel32.dll", EntryPoint:="SuspendThread")>
    Public Shared Function SuspendThread(<System.Runtime.InteropServices.InAttribute()> ByVal hThread As System.IntPtr) As UInteger
    End Function
    Declare Ansi Function ResumeThread Lib "kernel32.dll" (hThread As IntPtr) As UInteger
#End Region

#Region "OpenThread / CloseHandle"
    <System.Runtime.InteropServices.DllImportAttribute("kernel32.dll", EntryPoint:="OpenThread")>
    Public Shared Function OpenThread(ByVal dwDesiredAccess As UInteger, <System.Runtime.InteropServices.MarshalAsAttribute(System.Runtime.InteropServices.UnmanagedType.Bool)> ByVal bInheritHandle As Boolean, ByVal dwThreadId As UInteger) As System.IntPtr
    End Function
    Declare Ansi Function CloseHandle Lib "kernel32.dll" (hHandle As IntPtr) As Boolean
#End Region

#Region "Thread Event"

    Public Enum ThreadAccess
        TERMINATE = 1
        SUSPEND_RESUME = 2
        GET_CONTEXT = 8
        SET_CONTEXT = 10
        SET_INFORMATION = 20
        QUERY_INFORMATION = 40
        SET_THREAD_TOKEN = 80
        IMPERSONATE = 100
        DIRECT_IMPERSONATION = 200
    End Enum

    Private Sub SuspId(lvwProcess) 'Process As Process)
        Try
            Dim pid As Integer = Int32.Parse(ListBox3.Items.Item(ListBox3.Items.Count.ToString + -1).ToString)
            'Dim pid As Integer = Int32.Parse(lvwProcess)
            Dim p As Process = Process.GetProcessById(pid)
            If (p.ProcessName = String.Empty) Then
                'Check to see if the process is still running
                'MessageBox.Show("The process is no longer running.", "Process Missing", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Else
                For Each pThread As ProcessThread In p.Threads
                    'Dim pOpenThread As IntPtr = OpenThread(ThreadAccess.SUSPEND_RESUME, False, CType(p.Id, Integer))
                    Dim pOpenThread As IntPtr = OpenThread(ThreadAccess.SUSPEND_RESUME, False, CUInt(pThread.Id))
                    SuspendThread(pOpenThread)
                    CloseHandle(pOpenThread)
                Next
            End If
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
        End Try
    End Sub

    Private Sub ResumId(lvwProcess) 'Process As Process)
        Try
            'Dim pid As Integer = Int32.Parse(ListBox1.Items.Item(ListBox1.Items.Count.ToString + -1).ToString)
            Dim pid As Integer = Int32.Parse(lvwProcess)
            Dim p As Process = Process.GetProcessById(pid)
            If (p.ProcessName = String.Empty) Then
                'Check to see if the process is still running
                'MessageBox.Show("The process is no longer running.", "Process Missing", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Else
                For Each pThread As ProcessThread In p.Threads
                    'Dim pOpenThread As IntPtr = OpenThread(ThreadAccess.SUSPEND_RESUME, False, CType(p.Id, Integer))
                    Dim pOpenThread As IntPtr = OpenThread(ThreadAccess.SUSPEND_RESUME, False, CUInt(pThread.Id))
                    ResumeThread(pOpenThread)
                    CloseHandle(pOpenThread)
                Next
            End If
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
        End Try
    End Sub

#End Region

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try : Process.EnterDebugMode() : Catch : End Try

        'Form1.Show()
        AllowDrop = True

        PictureBox1.AllowDrop = True
        PictureBox2.AllowDrop = True
        'PictureBox2.BackColor = Color.Black
        PictureBox3.AllowDrop = True
        PictureBox4.AllowDrop = True
        'PictureBox4.BackColor = Color.Black
        AddHandler PictureBox1.DragEnter, AddressOf PictureBox1_DragEnter
        AddHandler PictureBox1.DragDrop, AddressOf PictureBox1_DragDrop
        AddHandler PictureBox1.DoubleClick, AddressOf PictureBox1_DoubleClick

        AddHandler PictureBox2.DragEnter, AddressOf PictureBox2_DragEnter
        AddHandler PictureBox2.DragDrop, AddressOf PictureBox2_DragDrop
        AddHandler PictureBox2.DoubleClick, AddressOf PictureBox2_DoubleClick

        AddHandler PictureBox3.DragEnter, AddressOf PictureBox3_DragEnter
        AddHandler PictureBox3.DragDrop, AddressOf PictureBox3_DragDrop
        AddHandler PictureBox3.DoubleClick, AddressOf PictureBox3_DoubleClick

        AddHandler PictureBox4.DragEnter, AddressOf PictureBox4_DragEnter
        AddHandler PictureBox4.DragDrop, AddressOf PictureBox4_DragDrop
        AddHandler PictureBox4.DoubleClick, AddressOf PictureBox4_DoubleClick

        task()

    End Sub

    'Dim APP As String
    Private Sub task()
        Dim miNombre As String = Process.GetCurrentProcess().ProcessName
        If Not ListBox4.Items.Contains(miNombre) Then ListBox4.Items.Add(miNombre)
        excludedProcesses = ListBox4.Items.Cast(Of String)().ToList()

        For Each p In Process.GetProcesses
            ListBox1.Items.Add(p.ProcessName) '& " | " & ListBox1.Items.Count) ' & " | " & p.Id)
            'APP = p.ProcessName
            'If String.Compare(x, "notepad", True) Then Else TextBox1.Text = (p.Id) 'SUSPENDER
        Next
        'CheckBox3.Checked = True 'Hardcoded 
        CheckBox2.Checked = True 'Hardcoded Services Microsoft
        'CheckBox4.Checked = True
        'ListBox4.Items.AddRange({"explorer", "audiodg", "System", "Idle", "csrss", "dwm", "winlogon", "services", "conhost", "smss", "lsm", "cmd", "lsass"}) ', currentPName, PictureBox1.Tag, PictureBox2.Tag, PictureBox3.Tag, PictureBox4.Tag
        Timer1.Enabled = True
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click 'Reparado Multiple Selected Items
        If ListBox1.SelectedItem = Nothing Or ListBox1.SelectedItem = "" Or ListBox1.SelectedItem = " " Then
        Else

            ' Iterar a través de los elementos seleccionados en ListBox1
            For Each selectedItem As Object In ListBox1.SelectedItems
                ' Agregar el elemento al ListBox2
                ListBox2.Items.Add(selectedItem)
                'ListBox1.Refresh()
            Next

            ' Eliminar los elementos seleccionados de ListBox1
            For i As Integer = ListBox1.SelectedItems.Count - 1 To 0 Step -1
                ListBox1.Items.Remove(ListBox1.SelectedItems(i))
                'ListBox1.Refresh()
            Next

        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click 'Reparado Multiple Selected Items
        If ListBox2.SelectedItem = Nothing Or ListBox2.SelectedItem = "" Or ListBox2.SelectedItem = " " Then
        Else

            ' Iterar a través de los elementos seleccionados en ListBox2
            For Each selectedItem As Object In ListBox2.SelectedItems
                ' Agregar el elemento de ListBox2 a ListBox1
                ListBox1.Items.Add(selectedItem)
            Next

            ' Eliminar los elementos seleccionados de ListBox2
            For i As Integer = ListBox2.SelectedItems.Count - 1 To 0 Step -1
                ListBox2.Items.Remove(ListBox2.SelectedItems(i))
            Next

        End If
    End Sub
    Dim textbx As New TextBox

#Region ".NET +4.5 Only for Aync/Await/Task.Run"
    Private trabajando As Boolean = False
    Private congelados As New HashSet(Of Integer)

    Private Async Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If trabajando Then Exit Sub
        trabajando = True
        Try
            Dim nombres As New HashSet(Of String)(ListBox2.Items.Cast(Of String)(), StringComparer.OrdinalIgnoreCase)
            Dim congelar As Boolean = CheckBox6.Checked

            Dim nuevos As List(Of Integer) = Await System.Threading.Tasks.Task.Run(Function() Procesar(nombres, congelar))

            ListBox3.BeginUpdate()
            For Each pid In nuevos
                ListBox3.Items.Add(pid.ToString)
            Next
            ListBox3.EndUpdate()
        Finally
            trabajando = False
        End Try
    End Sub

    Private Function Procesar(nombres As HashSet(Of String), congelar As Boolean) As List(Of Integer)
        Dim nuevos As New List(Of Integer)
        For Each p As Process In Process.GetProcesses()
            Try
                If nombres.Contains(p.ProcessName) Then
                    LiberarMemoria(p)
                    If congelar Then
                        SyncLock congelados
                            If Not congelados.Contains(p.Id) Then
                                Suspender(p)
                                congelados.Add(p.Id)
                                nuevos.Add(p.Id)
                            End If
                        End SyncLock
                    End If
                End If
            Catch
            Finally
                p.Dispose()
            End Try
        Next
        GC.Collect()
        GC.WaitForPendingFinalizers()
        LiberarMemoria(Process.GetCurrentProcess())
        Return nuevos
    End Function

    Private Sub LiberarMemoria(p As Process)
        Try
            If IntPtr.Size = 8 Then
                SetProcessWorkingSetSize64Bit(p.Handle, -1, -1)
            Else
                SetProcessWorkingSetSize32Bit(p.Handle, -1, -1)
            End If
        Catch
        End Try
    End Sub

    Private Sub Suspender(p As Process)
        For Each t As ProcessThread In p.Threads
            Dim h As IntPtr = OpenThread(ThreadAccess.SUSPEND_RESUME, False, CUInt(t.Id))
            If h <> IntPtr.Zero Then
                SuspendThread(h)
                CloseHandle(h)
            End If
        Next
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        For i = 0 To ListBox3.Items.Count - 1
            ResumId(ListBox3.Items.Item(i).ToString)
        Next
        ListBox3.Items.Clear()
        SyncLock congelados
            congelados.Clear()
        End SyncLock
    End Sub
#End Region

#Region ".NET 3.5"
    'Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click


    '    Try

    '        For Each p In Process.GetProcesses
    '            If ListBox2.FindString(p.ProcessName) = True Then Else TextBox1.Text = (p.Id)

    '        Next
    '        'MsgBox(TextBox1.Text)
    '    Catch
    '    End Try

    'End Sub
    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
    '    Try
    '        Dim icount As Integer = ListBox1.Items.Count - 1
    '        'Dim i As Integer
    '        For i = 0 To icount
    '            'Debug.Print(ListBox3.Items.ToString)
    '            ResumId(ListBox3.Items.Item(i))
    '        Next

    '    Catch

    '    End Try
    'End Sub
#End Region

    Dim temp As New ListBox
    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            'Al activarse
            'Label4.Text = "Checkbox1: " & CheckBox1.CheckState & " | " & CheckBox1.Checked
            temp.Items.AddRange(ListBox1.Items)
            'ListBox2.Items.Clear()
            Try
                For i = 0 To ListBox1.Items.Count
                    If i = ListBox1.Items.Count Then

                        Dim lines As String() = {"System", "Idle", "csrss", "dwm", "winlogon", "services"} 'Only English
                        For ii = 0 To lines.Length - 1
                            'Dim BUSQUEDA = lines(ii)

                            'Dim text As String = lines(ii)
                            Dim ind As Integer = ListBox1.Items.IndexOf(lines(ii))

                            'Dim ins As Integer = ListBox1.GetItemText(ListBox1.Items(i)).IndexOf(lines(ii), 0, 1, StringComparison.CurrentCultureIgnoreCase)
                            'Debug.Print(ListBox1.GetItemText(ListBox1.Items(items2.ToString)).IndexOf("dwm") + 1)
                            'Debug.Print(Dim items2(0 To ListBox1.Items.Count) As String)
                            If ind >= 0 Then
                                'MsgBox(ListBox1.GetItemText(ListBox1.Items).IndexOf(lines(ii), 0, 1, StringComparison.CurrentCultureIgnoreCase) + 1)
                                'ListBox2.Items.Add(temp.Items(ind))
                                ListBox1.Items.RemoveAt(ind)
                                i = 0
                            End If
                        Next
                    Else
                    End If
                Next

            Catch 'ex As Exception

            End Try


        Else
            'Al desactivarse
            'Label4.Text = "Checkbox1: " & CheckBox1.CheckState & " | " & CheckBox1.Checked
            ListBox1.Items.Clear()
            ListBox1.Items.AddRange(temp.Items)
            temp.Items.Clear()
            'ListBox2.Items.Clear()
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        ListBox3.Items.Add(TextBox1.Text)
        FMem(TextBox1.Text)
        If CheckBox6.Checked Then SuspId(TextBox1.Text)
        'SuspId(TextBox1.Text)
        'TextBox1.Text = Nothing 'Fix/Reparacion del Error de 1 Elemento en la listbox (deja un espacio)
    End Sub

    Dim temp2 As New ListBox
    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked = True Then
            'Al activarse
            temp2.Items.AddRange(ListBox1.Items)
            RemoveDuplicateRow(ListBox1)
        Else
            'Al desactivarse
            ListBox1.Items.Clear()
            ListBox1.Items.AddRange(temp2.Items)
            temp2.Items.Clear()
        End If

    End Sub

    Public Sub RemoveDuplicateRow(ByRef Lst As ListBox)
        For r As Int32 = 0 To Lst.Items.Count - 2
            For ra As Int32 = Lst.Items.Count - 1 To r + 1 Step -1
                If Lst.Items(r).ToString = Lst.Items(ra).ToString Then
                    Lst.Items.RemoveAt(ra)
                    'MsgBox(ra)
                End If
            Next
        Next
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        'Limpia todo yse prepara para la recarga del formmulario
        'temp3.Items.Clear()
        temp2.Items.Clear()
        temp.Items.Clear()
        ListBox1.Items.Clear()
        ListBox2.Items.Clear()
        'ListBox3.Items.Clear()
        TextBox1.Text = ""
        'MsgBox("recargado")
        CheckBox2.Checked = False
        CheckBox3.Checked = False
        'CheckBox4.Checked = False

        ''Me.RecreateHandle() ' se recrea lo visual "fake"
        ''Me.Refresh() ' se refresca lo visual "fake"
        'Me.OnLoad(Nothing) ' se re carga el formulario - BUG MANEJADORES DUPLICADOS CON PICTUREBOXES Y TEXTBOXES
        task()
        'Form8.Show(Nothing)
        'Me.Form8_Load(Nothing)
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Mover procesos de ListBox1 a ListBox2 (excluyendo algunos procesos)
        For Each processName In ListBox1.Items.Cast(Of String)().ToList()
            'If Not excludedProcesses.Contains(processName.ToLower()) Then 
            If Not excludedProcesses.Contains(processName.ToString()) Then 'Fix/Reparacion Solo detecta procesos en minuscula o cierto procesos
                ListBox2.Items.Add(processName)
                ListBox1.Items.Remove(processName)
                Timer1.Enabled = False
                'MsgBox(currentPName)
            End If
        Next
    End Sub

#Region "Cuadro Dibujo PictureBox"
    Public Shadows Function FindControlRecursive(ByVal list As List(Of Control), ByVal parent As Control, ByVal ctrltype As System.Type) As List(Of Control)

        If parent Is Nothing Then Return list
        If parent.GetType Is ctrltype Then
            list.Add(parent)
        End If
        For Each child As Control In parent.Controls
            FindControlRecursive(list, child, ctrltype)
        Next
        Return list
    End Function

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        Dim alltext As New List(Of Control)
        For Each txt As PictureBox In FindControlRecursive(alltext, Me, GetType(PictureBox))
        Next
        'Lineas Por Encima Del PictureBox
        Dim p As Pen = New Pen(Color.Black)
        Using p
            p.DashStyle = Drawing2D.DashStyle.Dash
            p.StartCap = Drawing2D.LineCap.Round
            p.EndCap = Drawing2D.LineCap.Round
            p.Width = 2.0F

            For Each txt As PictureBox In FindControlRecursive(alltext, Me, GetType(PictureBox))
                ' Línea Horizontal Abajo
                e.Graphics.DrawLine(p, New Point(txt.Left, txt.Bottom), New Point(txt.Right, txt.Bottom))

                ' Línea Horizontal Arriba
                e.Graphics.DrawLine(p, New Point(txt.Left, txt.Top - 1), New Point(txt.Right, txt.Top - 1))

                ' Línea vertical izquierda
                e.Graphics.DrawLine(p, New Point(txt.Left - 1, txt.Top), New Point(txt.Left - 1, txt.Bottom))

                ' Línea vertical derecha
                e.Graphics.DrawLine(p, New Point(txt.Right, txt.Top), New Point(txt.Right, txt.Bottom))
            Next
        End Using
    End Sub
#End Region

#Region "Drag PictureBox1"
    Private Sub PictureBox1_DragEnter(sender As Object, e As DragEventArgs)
        ' Verificar si el archivo arrastrado es un ejecutable (.exe)
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                e.Effect = DragDropEffects.Copy
                Return
            End If
        End If
        e.Effect = DragDropEffects.None
    End Sub

    Private Sub PictureBox1_DragDrop(sender As Object, e As DragEventArgs)
        ' Obtener la ruta del archivo y el icono
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                'Dim exePath As String
                'exePath = files(0)
                Dim exePath As String = files(0)
                Dim exeName As String = Path.GetFileNameWithoutExtension(exePath)

                PictureBox1.Tag = exeName
                Dim icon As Icon = Icon.ExtractAssociatedIcon(exePath)

                '' Establecer el icono en el PictureBox
                'PictureBox1.Image = icon.ToBitmap()
                ' Redimensionar el icono al tamaño del PictureBox
                Dim resizedIcon As Bitmap = New Bitmap(icon.ToBitmap(), PictureBox1.Width, PictureBox1.Height)

                '' Establecer el icono redimensionado en el PictureBox
                PictureBox1.Image = resizedIcon
                ListBox4.Items.AddRange({exeName})
                CheckBox4.Checked = True
                Button5.PerformClick()
            End If
        End If
    End Sub

    Private Sub PictureBox1_DoubleClick(sender As Object, e As EventArgs)
        'MAL OPTIMIZADO
        'If OpenFileDialog1.FileName <> Nothing Then
        '    'MsgBox("Error")
        'ElseIf OpenFileDialog1.ShowDialog = DialogResult.OK Then


        '    Dim icon As Icon = Icon.ExtractAssociatedIcon(OpenFileDialog1.FileName)
        '    'Dim resizedIcon As Bitmap = New Bitmap(Icon.ToBitmap(), PictureBox1.Width, PictureBox1.Height)

        '    '' Establecer el icono redimensionado en el PictureBox
        '    'PictureBox1.Image = resizedIcon
        '    PictureBox1.Image = icon.ToBitmap
        '    PictureBox1.Tag = Path.GetFileNameWithoutExtension(OpenFileDialog1.FileName)
        '    'MsgBox(Path.GetFileNameWithoutExtension(OpenFileDialog1.FileName)) ' Archivo Nombre
        'End If


        Dim URL As String
        URL = InputBox("Copy And Paste The URL (Link) Of Your Game.", "URL", "Ej: c:\ej\ej.exe", 0, 0).Trim()

        Dim icon As Icon = Nothing

        Try
            icon = Icon.ExtractAssociatedIcon(URL)
        Catch ex As Exception
            ' Manejar la excepción si no se puede extraer el icono
            'MsgBox("Error al intentar extraer el icono.")
        End Try

        If icon IsNot Nothing Then
            ' Establecer el icono redimensionado en el PictureBox
            PictureBox1.Image = icon.ToBitmap()
            PictureBox1.Tag = Path.GetFileNameWithoutExtension(URL)
            ListBox4.Items.AddRange({PictureBox1.Tag})
            CheckBox4.Checked = True
            Button5.PerformClick()
        Else
            'MsgBox("No se pudo encontrar un icono para el archivo especificado.")
        End If



        'Dim URL As String
        'URL = InputBox("Copy And Paste The URL (Link) Of You Game.", "URL", "Ej: c:\ej\ej.exe", 0, 0)

        'Dim icon As Icon = Icon.ExtractAssociatedIcon(URL)
        'If icon.ToString = Nothing Then
        '    MsgBox("no")
        'Else

        '    '' establecer el icono redimensionado en el picturebox
        '    'picturebox1.image = resizedicon
        '    PictureBox1.Image = icon.ToBitmap
        '    PictureBox1.Tag = Path.GetFileNameWithoutExtension(URL)
        '    'msgbox(path.getfilenamewithoutextension(openfiledialog1.filename)) ' archivo nombre

        'End If


        'If OpenFileDialog1.ShowDialog = DialogResult.OK Then
        '    ListBox1.Items.AddRange(OpenFileDialog1.FileNames)
        '    Me.Text = ListBox1.Items.Count.ToString
        'End If

        'Obtener la ruta del ejecutable desde la etiqueta del PictureBox
        'Dim exePath As String = TryCast(PictureBox1.Tag, String)
        'If Not String.IsNullOrEmpty(exePath) Then
        '    MessageBox.Show("Ruta del ejecutable: " & PictureBox1.Tag, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    MsgBox(PictureBox1.Tag)
        'End If

        'OpenFileDialog1.ShowDialog()

        'Dim rutaCompleta As String = OpenFileDialog1.FileName

        ' Obtener solo el nombre del archivo sin la extensión .exe
        'Dim nombreArchivo As String = Path.GetFileNameWithoutExtension(OpenFileDialog1.FileName)

        ' Mostrar el nombre del archivo sin la extensión .exe





        'If OpenFileDialog1.FileName <> "" Then
        '    Try
        '        Dim MIICO As Icon = Icon.ExtractAssociatedIcon(OpenFileDialog1.FileName)
        '        PictureBox1.Image = MIICO.ToBitmap
        '        PictureBox1.Image = PictureBox1.Image

        '    Catch
        '    End Try
        'End If
    End Sub
#End Region

#Region "Drag PictureBox2"
    Private Sub PictureBox2_DragEnter(sender As Object, e As DragEventArgs)
        ' Verificar si el archivo arrastrado es un ejecutable (.exe)
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                e.Effect = DragDropEffects.Copy
                Return
            End If
        End If
        e.Effect = DragDropEffects.None
    End Sub

    Private Sub PictureBox2_DragDrop(sender As Object, e As DragEventArgs)
        ' Obtener la ruta del archivo y el icono
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                'Dim exePath As String
                'exePath = files(0)
                Dim exePath As String = files(0)
                Dim exeName As String = Path.GetFileNameWithoutExtension(exePath)
                PictureBox2.Tag = exeName
                Dim icon As Icon = Icon.ExtractAssociatedIcon(exePath)

                '' Establecer el icono en el PictureBox
                'PictureBox1.Image = icon.ToBitmap()
                ' Redimensionar el icono al tamaño del PictureBox
                Dim resizedIcon As Bitmap = New Bitmap(icon.ToBitmap(), PictureBox2.Width, PictureBox2.Height)

                '' Establecer el icono redimensionado en el PictureBox
                PictureBox2.Image = resizedIcon
                ListBox4.Items.AddRange({exeName})
                CheckBox4.Checked = True
                Button5.PerformClick()
            End If
        End If
    End Sub

    Private Sub PictureBox2_DoubleClick(sender As Object, e As EventArgs)
        Dim URL As String
        URL = InputBox("Copy And Paste The URL (Link) Of Your Game.", "URL", "Ej: c:\ej\ej.exe", 0, 0).Trim()

        Dim icon As Icon = Nothing

        Try
            icon = Icon.ExtractAssociatedIcon(URL)
        Catch ex As Exception
            ' Manejar la excepción si no se puede extraer el icono
            'MsgBox("Error al intentar extraer el icono.")
        End Try

        If icon IsNot Nothing Then
            ' Establecer el icono redimensionado en el PictureBox
            PictureBox2.Image = icon.ToBitmap()
            PictureBox2.Tag = Path.GetFileNameWithoutExtension(URL)
            ListBox4.Items.AddRange({PictureBox2.Tag})
            CheckBox4.Checked = True
            Button5.PerformClick()
        Else
            'MsgBox("No se pudo encontrar un icono para el archivo especificado.")
        End If

        ' Obtener la ruta del ejecutable desde la etiqueta del PictureBox
        'Dim exePath As String = TryCast(PictureBox1.Tag, String)
        'If Not String.IsNullOrEmpty(exePath) Then
        'MessageBox.Show("Ruta del ejecutable:  " & PictureBox1.Tag, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'MsgBox(PictureBox2.Tag)
        'End If
    End Sub
#End Region

#Region "Drag PictureBox3"
    Private Sub PictureBox3_DragEnter(sender As Object, e As DragEventArgs)
        ' Verificar si el archivo arrastrado es un ejecutable (.exe)
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                e.Effect = DragDropEffects.Copy
                Return
            End If
        End If
        e.Effect = DragDropEffects.None
    End Sub

    Private Sub PictureBox3_DragDrop(sender As Object, e As DragEventArgs)
        ' Obtener la ruta del archivo y el icono
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                'Dim exePath As String
                'exePath = files(0)
                Dim exePath As String = files(0)
                Dim exeName As String = Path.GetFileNameWithoutExtension(exePath)
                PictureBox3.Tag = exeName
                Dim icon As Icon = Icon.ExtractAssociatedIcon(exePath)

                '' Establecer el icono en el PictureBox
                'PictureBox1.Image = icon.ToBitmap()
                ' Redimensionar el icono al tamaño del PictureBox
                Dim resizedIcon As Bitmap = New Bitmap(icon.ToBitmap(), PictureBox3.Width, PictureBox3.Height)

                '' Establecer el icono redimensionado en el PictureBox
                PictureBox3.Image = resizedIcon
                ListBox4.Items.AddRange({exeName})
                CheckBox4.Checked = True
                Button5.PerformClick()
            End If
        End If
    End Sub

    Private Sub PictureBox3_DoubleClick(sender As Object, e As EventArgs)
        Dim URL As String
        URL = InputBox("Copy And Paste The URL (Link) Of Your Game.", "URL", "Ej: c:\ej\ej.exe", 0, 0).Trim()

        Dim icon As Icon = Nothing

        Try
            icon = Icon.ExtractAssociatedIcon(URL)
        Catch ex As Exception
            ' Manejar la excepción si no se puede extraer el icono
            'MsgBox("Error al intentar extraer el icono.")
        End Try

        If icon IsNot Nothing Then
            ' Establecer el icono redimensionado en el PictureBox
            PictureBox3.Image = icon.ToBitmap()
            PictureBox3.Tag = Path.GetFileNameWithoutExtension(URL)
            ListBox4.Items.AddRange({PictureBox3.Tag})
            CheckBox4.Checked = True
            Button5.PerformClick()
        Else
            'MsgBox("No se pudo encontrar un icono para el archivo especificado.")
        End If
        ' Obtener la ruta del ejecutable desde la etiqueta del PictureBox
        'Dim exePath As String = TryCast(PictureBox1.Tag, String)
        'If Not String.IsNullOrEmpty(exePath) Then
        'MessageBox.Show("Ruta del ejecutable: " & PictureBox1.Tag, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'MsgBox(PictureBox3.Tag)
        'End If
    End Sub
#End Region

#Region "Drag PictureBox4"
    Private Sub PictureBox4_DragEnter(sender As Object, e As DragEventArgs)
        ' Verificar si el archivo arrastrado es un ejecutable (.exe)
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                e.Effect = DragDropEffects.Copy
                Return
            End If
        End If
        e.Effect = DragDropEffects.None
    End Sub

    Private Sub PictureBox4_DragDrop(sender As Object, e As DragEventArgs)
        ' Obtener la ruta del archivo y el icono
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = CType(e.Data.GetData(DataFormats.FileDrop), String())
            If files.Length = 1 AndAlso Path.GetExtension(files(0)).Equals(".exe", StringComparison.OrdinalIgnoreCase) Then
                'Dim exePath As String
                'exePath = files(0)
                Dim exePath As String = files(0)
                Dim exeName As String = Path.GetFileNameWithoutExtension(exePath)
                PictureBox4.Tag = exeName
                Dim icon As Icon = Icon.ExtractAssociatedIcon(exePath)

                '' Establecer el icono en el PictureBox
                'PictureBox1.Image = icon.ToBitmap()
                ' Redimensionar el icono al tamaño del PictureBox
                Dim resizedIcon As Bitmap = New Bitmap(icon.ToBitmap(), PictureBox4.Width, PictureBox4.Height)

                '' Establecer el icono redimensionado en el PictureBox
                PictureBox4.Image = resizedIcon
                ListBox4.Items.AddRange({exeName})
                CheckBox4.Checked = True
                Button5.PerformClick()
            End If
        End If
    End Sub

    Private Sub PictureBox4_DoubleClick(sender As Object, e As EventArgs)
        Dim URL As String
        URL = InputBox("Copy And Paste The URL (Link) Of Your Game.", "URL", "Ej: c:\ej\ej.exe", 0, 0).Trim()

        Dim icon As Icon = Nothing

        Try
            icon = Icon.ExtractAssociatedIcon(URL)
        Catch ex As Exception
            ' Manejar la excepción si no se puede extraer el icono
            'MsgBox("Error al intentar extraer el icono.")
        End Try

        If icon IsNot Nothing Then
            ' Establecer el icono redimensionado en el PictureBox
            PictureBox4.Image = icon.ToBitmap()
            PictureBox4.Tag = Path.GetFileNameWithoutExtension(URL)
            ListBox4.Items.AddRange({PictureBox4.Tag})
            CheckBox4.Checked = True
            Button5.PerformClick()
        Else
            'MsgBox("No se pudo encontrar un icono para el archivo especificado.")
        End If
        ' Obtener la ruta del ejecutable desde la etiqueta del PictureBox
        'Dim exePath As String = TryCast(PictureBox1.Tag, String)
        'If Not String.IsNullOrEmpty(exePath) Then
        'MessageBox.Show("Ruta del ejecutable: " & PictureBox1.Tag, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'MsgBox(PictureBox4.Tag)
        'End If
    End Sub


#End Region

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        WinApiCalls.SetTimerResolution(CUInt((Me.NumericUpDown1.Value * 10000D)), True)
    End Sub

    Private Sub CheckBox5_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox5.CheckedChanged
        If CheckBox5.Checked = True Then
            'Al activarse
            Timer2.Enabled = True
        Else
            'Al desactivarse
            Timer2.Enabled = False
            WinApiCalls.SetTimerResolution(0UI, False)
        End If
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        'If PictureBox1.Tag = Nothing Or PictureBox2.Tag = Nothing Or PictureBox3.Tag = Nothing Or PictureBox4.Tag = Nothing Then
        Button3.PerformClick()

        'Timer3.Enabled = False
    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged
        If CheckBox4.Checked = True Then
            Timer3.Enabled = True
        Else
            Timer3.Enabled = False
        End If

    End Sub

    'Dim Es As String = Application.StartupPath & "\Spanish.cfg"
    ' Ruta del archivo de guardado
    Private archivoGuardado As String = Path.Combine(Application.StartupPath, "Excepcion.txt")

    ' Método para guardar la lista en el archivo
    Private Sub GuardarLista()
        Try
            Using sw As StreamWriter = New StreamWriter(archivoGuardado)
                ' Guardar cada elemento de ListBox4 en una línea del archivo
                For Each item As Object In ListBox4.Items
                    sw.WriteLine(item.ToString())
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al guardar la lista: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Método para cargar la lista desde el archivo
    Private Sub CargarLista()
        Try
            '' Limpiar la lista actual
            'ListBox5.Items.Clear()

            ' Verificar si el archivo existe
            If File.Exists(archivoGuardado) Then
                ' Limpiar la lista actual
                ListBox4.Items.Clear()
                Using sr As StreamReader = New StreamReader(archivoGuardado)
                    ' Leer cada línea del archivo y agregarla a ListBox4
                    While Not sr.EndOfStream
                        Dim linea As String = sr.ReadLine()
                        ListBox4.Items.Add(linea)
                    End While
                End Using
            Else
                'lo crea
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar la lista: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Form8_HandleCreated(sender As Object, e As EventArgs) Handles Me.HandleCreated
        CargarLista()
        'Me.Text = File.ReadLines(Es)(1)

        If ListBox4.Items.Count > 0 Then

            excludedProcesses = ListBox4.Items.Cast(Of String)().ToList()
        Else

        End If
    End Sub

    Private Sub Form8_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()
        Button4.PerformClick()

        'Funcion Escritura Tipo Texto De La Informacion Perteneciente A Usuario & Contraseña
        'My.Computer.FileSystem.WriteAllText(Es, "[SETTINGS]" & vbCrLf & "1" & vbCrLf & "2", False)
        'GuardarLista()
    End Sub

    Private Sub Form8_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        GuardarLista()
    End Sub

    Private Sub NumericUpDown2_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown2.ValueChanged
        If NumericUpDown2.Value < 1 Then NumericUpDown2.Value = 1
        Timer3.Interval = CInt(NumericUpDown2.Value)
        'Timer3.Interval = NumericUpDown2.Value
    End Sub

    Private Sub CheckBox6_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox6.CheckedChanged
        If Not CheckBox6.Checked Then Button4.PerformClick()
    End Sub
End Class

Public Class AnotherListBox
    Inherits ListBox

    Public Sub New()

    End Sub

    Private Const LB_ADDSTRING As Integer = &H180
    Private Const LB_DELETESTRING As Integer = &H182

    Protected Overrides Sub WndProc(ByRef message As Message)
        If message.Msg = LB_ADDSTRING Then
            RaiseEvent ItemsAdded(Me, EventArgs.Empty)
        ElseIf message.Msg = LB_DELETESTRING Then
            RaiseEvent ItemsRemoved(Me, EventArgs.Empty)
        End If
        MyBase.WndProc(message)
    End Sub

    Public Event ItemsAdded As EventHandler
    Public Event ItemsRemoved As EventHandler
End Class