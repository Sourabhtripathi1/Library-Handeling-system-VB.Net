<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Pay_fine
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Pay_fine))
        Me.id = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.con = New System.Windows.Forms.TextBox()
        Me.email = New System.Windows.Forms.TextBox()
        Me.na = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.fine = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.amt = New System.Windows.Forms.TextBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'id
        '
        Me.id.AllowDrop = True
        Me.id.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.id.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource
        Me.id.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!)
        Me.id.FormattingEnabled = True
        Me.id.Location = New System.Drawing.Point(670, 266)
        Me.id.Name = "id"
        Me.id.Size = New System.Drawing.Size(642, 44)
        Me.id.TabIndex = 55
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(276, 473)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(117, 36)
        Me.Label6.TabIndex = 53
        Me.Label6.Text = "Contact"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(273, 554)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(114, 36)
        Me.Label7.TabIndex = 52
        Me.Label7.Text = "E - mail"
        '
        'con
        '
        Me.con.Enabled = False
        Me.con.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.con.Location = New System.Drawing.Point(670, 468)
        Me.con.Name = "con"
        Me.con.Size = New System.Drawing.Size(642, 41)
        Me.con.TabIndex = 49
        '
        'email
        '
        Me.email.Enabled = False
        Me.email.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.email.Location = New System.Drawing.Point(670, 549)
        Me.email.Name = "email"
        Me.email.Size = New System.Drawing.Size(642, 41)
        Me.email.TabIndex = 51
        '
        'na
        '
        Me.na.Enabled = False
        Me.na.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.na.Location = New System.Drawing.Point(670, 397)
        Me.na.Name = "na"
        Me.na.Size = New System.Drawing.Size(642, 41)
        Me.na.TabIndex = 47
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(276, 402)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(92, 36)
        Me.Label2.TabIndex = 48
        Me.Label2.Text = "Name"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(276, 266)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(155, 36)
        Me.Label1.TabIndex = 46
        Me.Label1.Text = "Member Id"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(273, 639)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(192, 36)
        Me.Label3.TabIndex = 57
        Me.Label3.Text = "Pending Fine"
        '
        'fine
        '
        Me.fine.Enabled = False
        Me.fine.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fine.Location = New System.Drawing.Point(670, 634)
        Me.fine.Name = "fine"
        Me.fine.Size = New System.Drawing.Size(642, 41)
        Me.fine.TabIndex = 56
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(273, 720)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(289, 36)
        Me.Label4.TabIndex = 59
        Me.Label4.Text = "Enter Amount to Pay"
        '
        'amt
        '
        Me.amt.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.amt.Location = New System.Drawing.Point(670, 715)
        Me.amt.Name = "amt"
        Me.amt.Size = New System.Drawing.Size(642, 41)
        Me.amt.TabIndex = 58
        '
        'Button3
        '
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Image = CType(resources.GetObject("Button3.Image"), System.Drawing.Image)
        Me.Button3.Location = New System.Drawing.Point(1785, 12)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(91, 94)
        Me.Button3.TabIndex = 64
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.Image = CType(resources.GetObject("Button4.Image"), System.Drawing.Image)
        Me.Button4.Location = New System.Drawing.Point(1681, 12)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(98, 94)
        Me.Button4.TabIndex = 63
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Button1.Location = New System.Drawing.Point(1500, 390)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(137, 122)
        Me.Button1.TabIndex = 65
        Me.Button1.Text = "Pay"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Stencil", 28.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label18.Location = New System.Drawing.Point(0, 12)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(695, 57)
        Me.Label18.TabIndex = 66
        Me.Label18.Text = "Library handeling system"
        '
        'Pay_fine
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1810, 929)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.amt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.fine)
        Me.Controls.Add(Me.id)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.con)
        Me.Controls.Add(Me.email)
        Me.Controls.Add(Me.na)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Pay_fine"
        Me.Text = "Pay_fine"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents id As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents con As TextBox
    Friend WithEvents email As TextBox
    Friend WithEvents na As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents fine As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents amt As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Label18 As Label
End Class
