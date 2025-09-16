<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.monday = New System.Windows.Forms.TextBox()
        Me.tuesday = New System.Windows.Forms.TextBox()
        Me.wednesday = New System.Windows.Forms.TextBox()
        Me.thursday = New System.Windows.Forms.TextBox()
        Me.friday = New System.Windows.Forms.TextBox()
        Me.saturday = New System.Windows.Forms.TextBox()
        Me.sunday = New System.Windows.Forms.TextBox()
        Me.calculate = New System.Windows.Forms.Button()
        Me.total = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'monday
        '
        Me.monday.Location = New System.Drawing.Point(311, 91)
        Me.monday.Name = "monday"
        Me.monday.Size = New System.Drawing.Size(100, 20)
        Me.monday.TabIndex = 0
        '
        'tuesday
        '
        Me.tuesday.Location = New System.Drawing.Point(311, 117)
        Me.tuesday.Name = "tuesday"
        Me.tuesday.Size = New System.Drawing.Size(100, 20)
        Me.tuesday.TabIndex = 1
        '
        'wednesday
        '
        Me.wednesday.Location = New System.Drawing.Point(311, 143)
        Me.wednesday.Name = "wednesday"
        Me.wednesday.Size = New System.Drawing.Size(100, 20)
        Me.wednesday.TabIndex = 2
        '
        'thursday
        '
        Me.thursday.Location = New System.Drawing.Point(311, 169)
        Me.thursday.Name = "thursday"
        Me.thursday.Size = New System.Drawing.Size(100, 20)
        Me.thursday.TabIndex = 3
        '
        'friday
        '
        Me.friday.Location = New System.Drawing.Point(311, 195)
        Me.friday.Name = "friday"
        Me.friday.Size = New System.Drawing.Size(100, 20)
        Me.friday.TabIndex = 4
        '
        'saturday
        '
        Me.saturday.Location = New System.Drawing.Point(311, 221)
        Me.saturday.Name = "saturday"
        Me.saturday.Size = New System.Drawing.Size(100, 20)
        Me.saturday.TabIndex = 5
        '
        'sunday
        '
        Me.sunday.Location = New System.Drawing.Point(311, 247)
        Me.sunday.Name = "sunday"
        Me.sunday.Size = New System.Drawing.Size(100, 20)
        Me.sunday.TabIndex = 6
        '
        'calculate
        '
        Me.calculate.Location = New System.Drawing.Point(322, 285)
        Me.calculate.Name = "calculate"
        Me.calculate.Size = New System.Drawing.Size(75, 23)
        Me.calculate.TabIndex = 7
        Me.calculate.Text = "Calculate"
        Me.calculate.UseVisualStyleBackColor = True
        '
        'total
        '
        Me.total.AutoSize = True
        Me.total.Location = New System.Drawing.Point(317, 62)
        Me.total.Name = "total"
        Me.total.Size = New System.Drawing.Size(80, 13)
        Me.total.TabIndex = 8
        Me.total.Text = "Total Expenses"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(260, 98)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "monday"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(260, 124)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 13)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "tuesday"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(244, 150)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(61, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "wednesday"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(258, 176)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(47, 13)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "thursday"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(266, 202)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(32, 13)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "friday"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(257, 228)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 13)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "saturday"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(264, 254)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(41, 13)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "sunday"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.total)
        Me.Controls.Add(Me.calculate)
        Me.Controls.Add(Me.sunday)
        Me.Controls.Add(Me.saturday)
        Me.Controls.Add(Me.friday)
        Me.Controls.Add(Me.thursday)
        Me.Controls.Add(Me.wednesday)
        Me.Controls.Add(Me.tuesday)
        Me.Controls.Add(Me.monday)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents monday As TextBox
    Friend WithEvents tuesday As TextBox
    Friend WithEvents wednesday As TextBox
    Friend WithEvents thursday As TextBox
    Friend WithEvents friday As TextBox
    Friend WithEvents saturday As TextBox
    Friend WithEvents sunday As TextBox
    Friend WithEvents calculate As Button
    Friend WithEvents total As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
End Class
