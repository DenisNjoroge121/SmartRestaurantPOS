<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainPOS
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
        Me.components = New System.ComponentModel.Container()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OrderToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.statusStripMain = New System.Windows.Forms.StatusStrip()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.lblStatus = New System.Windows.Forms.ToolStripLabel()
        Me.lblClock = New System.Windows.Forms.ToolStripLabel()
        Me.tmrClock = New System.Windows.Forms.Timer(Me.components)
        Me.grpMenu = New System.Windows.Forms.GroupBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnAddItem = New System.Windows.Forms.Button()
        Me.txtNotes = New System.Windows.Forms.TextBox()
        Me.nudQuantity = New System.Windows.Forms.NumericUpDown()
        Me.lstMenuItems = New System.Windows.Forms.ListBox()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnClearOrder = New System.Windows.Forms.Button()
        Me.btnCheckout = New System.Windows.Forms.Button()
        Me.lblGrandTotalValue = New System.Windows.Forms.Label()
        Me.lblVatValue = New System.Windows.Forms.Label()
        Me.lblDiscountValue = New System.Windows.Forms.Label()
        Me.lblSubtotalValue = New System.Windows.Forms.Label()
        Me.grpServiceType = New System.Windows.Forms.GroupBox()
        Me.rbTakeaway = New System.Windows.Forms.RadioButton()
        Me.rbDineIn = New System.Windows.Forms.RadioButton()
        Me.cmbDiscount = New System.Windows.Forms.ComboBox()
        Me.btnRemoveItem = New System.Windows.Forms.Button()
        Me.lstOrderLines = New System.Windows.Forms.ListBox()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.grpMenu.SuspendLayout()
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.grpServiceType.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.OrderToolStripMenuItem, Me.HelpToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1069, 28)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(46, 24)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'OrderToolStripMenuItem
        '
        Me.OrderToolStripMenuItem.Name = "OrderToolStripMenuItem"
        Me.OrderToolStripMenuItem.Size = New System.Drawing.Size(61, 24)
        Me.OrderToolStripMenuItem.Text = "Order"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(55, 24)
        Me.HelpToolStripMenuItem.Text = "Help"
        '
        'statusStripMain
        '
        Me.statusStripMain.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.statusStripMain.Location = New System.Drawing.Point(0, 557)
        Me.statusStripMain.Name = "statusStripMain"
        Me.statusStripMain.Size = New System.Drawing.Size(1069, 22)
        Me.statusStripMain.TabIndex = 1
        Me.statusStripMain.Text = "StatusStrip"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatus, Me.lblClock})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 28)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(1069, 25)
        Me.ToolStrip1.TabIndex = 2
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(113, 22)
        Me.lblStatus.Text = "ToolStripLabel1"
        '
        'lblClock
        '
        Me.lblClock.Name = "lblClock"
        Me.lblClock.Size = New System.Drawing.Size(113, 22)
        Me.lblClock.Text = "ToolStripLabel1"
        '
        'tmrClock
        '
        Me.tmrClock.Enabled = True
        Me.tmrClock.Interval = 1000
        '
        'grpMenu
        '
        Me.grpMenu.Controls.Add(Me.Label3)
        Me.grpMenu.Controls.Add(Me.Label2)
        Me.grpMenu.Controls.Add(Me.Label1)
        Me.grpMenu.Controls.Add(Me.btnAddItem)
        Me.grpMenu.Controls.Add(Me.txtNotes)
        Me.grpMenu.Controls.Add(Me.nudQuantity)
        Me.grpMenu.Controls.Add(Me.lstMenuItems)
        Me.grpMenu.Controls.Add(Me.cmbCategory)
        Me.grpMenu.Location = New System.Drawing.Point(15, 58)
        Me.grpMenu.Name = "grpMenu"
        Me.grpMenu.Size = New System.Drawing.Size(491, 496)
        Me.grpMenu.TabIndex = 3
        Me.grpMenu.TabStop = False
        Me.grpMenu.Text = "Menu Selection"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(31, 286)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 16)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Special Notes"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(31, 207)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 16)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Quantity"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(31, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Select Category"
        '
        'btnAddItem
        '
        Me.btnAddItem.Location = New System.Drawing.Point(84, 439)
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.Size = New System.Drawing.Size(253, 33)
        Me.btnAddItem.TabIndex = 4
        Me.btnAddItem.Text = "Add Order"
        Me.btnAddItem.UseVisualStyleBackColor = True
        '
        'txtNotes
        '
        Me.txtNotes.Location = New System.Drawing.Point(34, 313)
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtNotes.Size = New System.Drawing.Size(421, 111)
        Me.txtNotes.TabIndex = 3
        '
        'nudQuantity
        '
        Me.nudQuantity.Location = New System.Drawing.Point(34, 239)
        Me.nudQuantity.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudQuantity.Name = "nudQuantity"
        Me.nudQuantity.Size = New System.Drawing.Size(190, 22)
        Me.nudQuantity.TabIndex = 2
        Me.nudQuantity.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lstMenuItems
        '
        Me.lstMenuItems.FormattingEnabled = True
        Me.lstMenuItems.ItemHeight = 16
        Me.lstMenuItems.Location = New System.Drawing.Point(34, 86)
        Me.lstMenuItems.Name = "lstMenuItems"
        Me.lstMenuItems.Size = New System.Drawing.Size(421, 100)
        Me.lstMenuItems.TabIndex = 1
        '
        'cmbCategory
        '
        Me.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.Location = New System.Drawing.Point(175, 39)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(280, 24)
        Me.cmbCategory.TabIndex = 0
        '
        'errProvider
        '
        Me.errProvider.ContainerControl = Me
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.btnClearOrder)
        Me.GroupBox1.Controls.Add(Me.btnCheckout)
        Me.GroupBox1.Controls.Add(Me.lblGrandTotalValue)
        Me.GroupBox1.Controls.Add(Me.lblVatValue)
        Me.GroupBox1.Controls.Add(Me.lblDiscountValue)
        Me.GroupBox1.Controls.Add(Me.lblSubtotalValue)
        Me.GroupBox1.Controls.Add(Me.grpServiceType)
        Me.GroupBox1.Controls.Add(Me.cmbDiscount)
        Me.GroupBox1.Controls.Add(Me.btnRemoveItem)
        Me.GroupBox1.Controls.Add(Me.lstOrderLines)
        Me.GroupBox1.Location = New System.Drawing.Point(546, 53)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(489, 501)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Active Order and Total"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(202, 397)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(114, 20)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Grand Total:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(219, 364)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(71, 16)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "VAT (16%)"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(219, 330)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(59, 16)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Discount"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(219, 291)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(56, 16)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Subtotal"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(219, 227)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 16)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "Apply Discount"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(31, 36)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(61, 16)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "OrderList"
        '
        'btnClearOrder
        '
        Me.btnClearOrder.Location = New System.Drawing.Point(34, 462)
        Me.btnClearOrder.Name = "btnClearOrder"
        Me.btnClearOrder.Size = New System.Drawing.Size(197, 31)
        Me.btnClearOrder.TabIndex = 10
        Me.btnClearOrder.Text = "Clear Order"
        Me.btnClearOrder.UseVisualStyleBackColor = True
        '
        'btnCheckout
        '
        Me.btnCheckout.Location = New System.Drawing.Point(277, 462)
        Me.btnCheckout.Name = "btnCheckout"
        Me.btnCheckout.Size = New System.Drawing.Size(165, 33)
        Me.btnCheckout.TabIndex = 9
        Me.btnCheckout.Text = "Checkout / Receipt"
        Me.btnCheckout.UseVisualStyleBackColor = True
        '
        'lblGrandTotalValue
        '
        Me.lblGrandTotalValue.AutoSize = True
        Me.lblGrandTotalValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrandTotalValue.Location = New System.Drawing.Point(376, 397)
        Me.lblGrandTotalValue.Name = "lblGrandTotalValue"
        Me.lblGrandTotalValue.Size = New System.Drawing.Size(65, 20)
        Me.lblGrandTotalValue.TabIndex = 8
        Me.lblGrandTotalValue.Text = "Label1"
        '
        'lblVatValue
        '
        Me.lblVatValue.AutoSize = True
        Me.lblVatValue.Location = New System.Drawing.Point(393, 364)
        Me.lblVatValue.Name = "lblVatValue"
        Me.lblVatValue.Size = New System.Drawing.Size(48, 16)
        Me.lblVatValue.TabIndex = 7
        Me.lblVatValue.Text = "Label1"
        '
        'lblDiscountValue
        '
        Me.lblDiscountValue.AutoSize = True
        Me.lblDiscountValue.Location = New System.Drawing.Point(393, 330)
        Me.lblDiscountValue.Name = "lblDiscountValue"
        Me.lblDiscountValue.Size = New System.Drawing.Size(48, 16)
        Me.lblDiscountValue.TabIndex = 6
        Me.lblDiscountValue.Text = "Label1"
        '
        'lblSubtotalValue
        '
        Me.lblSubtotalValue.AutoSize = True
        Me.lblSubtotalValue.Location = New System.Drawing.Point(393, 291)
        Me.lblSubtotalValue.Name = "lblSubtotalValue"
        Me.lblSubtotalValue.Size = New System.Drawing.Size(48, 16)
        Me.lblSubtotalValue.TabIndex = 5
        Me.lblSubtotalValue.Text = "Label1"
        '
        'grpServiceType
        '
        Me.grpServiceType.Controls.Add(Me.rbTakeaway)
        Me.grpServiceType.Controls.Add(Me.rbDineIn)
        Me.grpServiceType.Location = New System.Drawing.Point(34, 227)
        Me.grpServiceType.Name = "grpServiceType"
        Me.grpServiceType.Size = New System.Drawing.Size(146, 92)
        Me.grpServiceType.TabIndex = 4
        Me.grpServiceType.TabStop = False
        Me.grpServiceType.Text = "Order Type"
        '
        'rbTakeaway
        '
        Me.rbTakeaway.AutoSize = True
        Me.rbTakeaway.Location = New System.Drawing.Point(6, 47)
        Me.rbTakeaway.Name = "rbTakeaway"
        Me.rbTakeaway.Size = New System.Drawing.Size(92, 20)
        Me.rbTakeaway.TabIndex = 4
        Me.rbTakeaway.TabStop = True
        Me.rbTakeaway.Text = "Takeaway"
        Me.rbTakeaway.UseVisualStyleBackColor = True
        '
        'rbDineIn
        '
        Me.rbDineIn.AutoSize = True
        Me.rbDineIn.Location = New System.Drawing.Point(6, 21)
        Me.rbDineIn.Name = "rbDineIn"
        Me.rbDineIn.Size = New System.Drawing.Size(69, 20)
        Me.rbDineIn.TabIndex = 3
        Me.rbDineIn.TabStop = True
        Me.rbDineIn.Text = "Dine In"
        Me.rbDineIn.UseVisualStyleBackColor = True
        '
        'cmbDiscount
        '
        Me.cmbDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDiscount.FormattingEnabled = True
        Me.cmbDiscount.Location = New System.Drawing.Point(222, 248)
        Me.cmbDiscount.Name = "cmbDiscount"
        Me.cmbDiscount.Size = New System.Drawing.Size(219, 24)
        Me.cmbDiscount.TabIndex = 2
        '
        'btnRemoveItem
        '
        Me.btnRemoveItem.Location = New System.Drawing.Point(84, 183)
        Me.btnRemoveItem.Name = "btnRemoveItem"
        Me.btnRemoveItem.Size = New System.Drawing.Size(275, 28)
        Me.btnRemoveItem.TabIndex = 1
        Me.btnRemoveItem.Text = "Remove Selected"
        Me.btnRemoveItem.UseVisualStyleBackColor = True
        '
        'lstOrderLines
        '
        Me.lstOrderLines.FormattingEnabled = True
        Me.lstOrderLines.ItemHeight = 16
        Me.lstOrderLines.Location = New System.Drawing.Point(34, 66)
        Me.lstOrderLines.Name = "lstOrderLines"
        Me.lstOrderLines.Size = New System.Drawing.Size(408, 100)
        Me.lstOrderLines.TabIndex = 0
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'MainPOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1069, 579)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grpMenu)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.statusStripMain)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "MainPOS"
        Me.Text = "MainPOS"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.grpMenu.ResumeLayout(False)
        Me.grpMenu.PerformLayout()
        CType(Me.nudQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.grpServiceType.ResumeLayout(False)
        Me.grpServiceType.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OrderToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents statusStripMain As StatusStrip
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents lblStatus As ToolStripLabel
    Friend WithEvents lblClock As ToolStripLabel
    Friend WithEvents tmrClock As Timer
    Friend WithEvents grpMenu As GroupBox
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents btnAddItem As Button
    Friend WithEvents txtNotes As TextBox
    Friend WithEvents nudQuantity As NumericUpDown
    Friend WithEvents errProvider As ErrorProvider
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnRemoveItem As Button
    Friend WithEvents lstOrderLines As ListBox
    Friend WithEvents grpServiceType As GroupBox
    Friend WithEvents rbTakeaway As RadioButton
    Friend WithEvents rbDineIn As RadioButton
    Friend WithEvents cmbDiscount As ComboBox
    Friend WithEvents btnClearOrder As Button
    Friend WithEvents btnCheckout As Button
    Friend WithEvents lblGrandTotalValue As Label
    Friend WithEvents lblVatValue As Label
    Friend WithEvents lblDiscountValue As Label
    Friend WithEvents lblSubtotalValue As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lstMenuItems As ListBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
End Class
