<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmStaff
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
        dgvStaffInformation = New DataGridView()
        btnReturn = New Button()
        lblSelectStaffID = New Label()
        btnAddStaffMember = New Button()
        btnRemoveStaffMember = New Button()
        txtFirstName = New TextBox()
        txtMiddleName = New TextBox()
        txtLastName = New TextBox()
        lblFirstName = New Label()
        lblMiddleName = New Label()
        lblLastName = New Label()
        lblDesignation = New Label()
        cbDesignation = New ComboBox()
        lblHireDate = New Label()
        txtContactNumber = New TextBox()
        lblContactNumber = New Label()
        lblStaffList = New Label()
        lblPosition = New Label()
        cbPosition = New ComboBox()
        dtpHireDate = New DateTimePicker()
        txtStaffID = New TextBox()
        btnUpdateStaffInfo = New Button()
        CType(dgvStaffInformation, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvStaffInformation
        ' 
        dgvStaffInformation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStaffInformation.Location = New Point(455, 78)
        dgvStaffInformation.Name = "dgvStaffInformation"
        dgvStaffInformation.Size = New Size(594, 540)
        dgvStaffInformation.TabIndex = 0
        ' 
        ' btnReturn
        ' 
        btnReturn.Location = New Point(12, 12)
        btnReturn.Name = "btnReturn"
        btnReturn.Size = New Size(73, 63)
        btnReturn.TabIndex = 2
        btnReturn.Text = "Return"
        btnReturn.UseVisualStyleBackColor = True
        ' 
        ' lblSelectStaffID
        ' 
        lblSelectStaffID.AutoSize = True
        lblSelectStaffID.Location = New Point(12, 103)
        lblSelectStaffID.Name = "lblSelectStaffID"
        lblSelectStaffID.Size = New Size(48, 15)
        lblSelectStaffID.TabIndex = 10
        lblSelectStaffID.Text = "Staff ID:"
        ' 
        ' btnAddStaffMember
        ' 
        btnAddStaffMember.Location = New Point(131, 475)
        btnAddStaffMember.Name = "btnAddStaffMember"
        btnAddStaffMember.Size = New Size(103, 63)
        btnAddStaffMember.TabIndex = 11
        btnAddStaffMember.Text = "ADD STAFF MEMBER"
        btnAddStaffMember.UseVisualStyleBackColor = True
        ' 
        ' btnRemoveStaffMember
        ' 
        btnRemoveStaffMember.Location = New Point(13, 475)
        btnRemoveStaffMember.Name = "btnRemoveStaffMember"
        btnRemoveStaffMember.Size = New Size(99, 63)
        btnRemoveStaffMember.TabIndex = 14
        btnRemoveStaffMember.Text = "REMOVE STAFF MEMBER"
        btnRemoveStaffMember.UseVisualStyleBackColor = True
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(13, 267)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(150, 23)
        txtFirstName.TabIndex = 22
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Location = New Point(12, 212)
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.Size = New Size(150, 23)
        txtMiddleName.TabIndex = 21
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(13, 157)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(150, 23)
        txtLastName.TabIndex = 20
        ' 
        ' lblFirstName
        ' 
        lblFirstName.AutoSize = True
        lblFirstName.Location = New Point(13, 249)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(67, 15)
        lblFirstName.TabIndex = 19
        lblFirstName.Text = "First Name:"
        ' 
        ' lblMiddleName
        ' 
        lblMiddleName.AutoSize = True
        lblMiddleName.Location = New Point(13, 194)
        lblMiddleName.Name = "lblMiddleName"
        lblMiddleName.Size = New Size(82, 15)
        lblMiddleName.TabIndex = 18
        lblMiddleName.Text = "Middle Name:"
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Location = New Point(13, 139)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(66, 15)
        lblLastName.TabIndex = 17
        lblLastName.Text = "Last Name:"
        ' 
        ' lblDesignation
        ' 
        lblDesignation.AutoSize = True
        lblDesignation.Location = New Point(228, 139)
        lblDesignation.Name = "lblDesignation"
        lblDesignation.Size = New Size(73, 15)
        lblDesignation.TabIndex = 23
        lblDesignation.Text = "Designation:"
        ' 
        ' cbDesignation
        ' 
        cbDesignation.FormattingEnabled = True
        cbDesignation.Location = New Point(228, 157)
        cbDesignation.Name = "cbDesignation"
        cbDesignation.Size = New Size(172, 23)
        cbDesignation.TabIndex = 24
        ' 
        ' lblHireDate
        ' 
        lblHireDate.AutoSize = True
        lblHireDate.Location = New Point(13, 375)
        lblHireDate.Name = "lblHireDate"
        lblHireDate.Size = New Size(59, 15)
        lblHireDate.TabIndex = 25
        lblHireDate.Text = "Hire Date:"
        ' 
        ' txtContactNumber
        ' 
        txtContactNumber.Location = New Point(13, 340)
        txtContactNumber.Name = "txtContactNumber"
        txtContactNumber.Size = New Size(150, 23)
        txtContactNumber.TabIndex = 28
        ' 
        ' lblContactNumber
        ' 
        lblContactNumber.AutoSize = True
        lblContactNumber.Location = New Point(13, 322)
        lblContactNumber.Name = "lblContactNumber"
        lblContactNumber.Size = New Size(99, 15)
        lblContactNumber.TabIndex = 27
        lblContactNumber.Text = "Contact Number:"
        ' 
        ' lblStaffList
        ' 
        lblStaffList.Location = New Point(455, 51)
        lblStaffList.Name = "lblStaffList"
        lblStaffList.Size = New Size(594, 15)
        lblStaffList.TabIndex = 29
        lblStaffList.Text = "STAFF LIST"
        lblStaffList.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPosition
        ' 
        lblPosition.AutoSize = True
        lblPosition.Location = New Point(228, 194)
        lblPosition.Name = "lblPosition"
        lblPosition.Size = New Size(53, 15)
        lblPosition.TabIndex = 30
        lblPosition.Text = "Position:"
        ' 
        ' cbPosition
        ' 
        cbPosition.FormattingEnabled = True
        cbPosition.Location = New Point(228, 212)
        cbPosition.Name = "cbPosition"
        cbPosition.Size = New Size(172, 23)
        cbPosition.TabIndex = 31
        ' 
        ' dtpHireDate
        ' 
        dtpHireDate.Location = New Point(12, 393)
        dtpHireDate.Name = "dtpHireDate"
        dtpHireDate.Size = New Size(200, 23)
        dtpHireDate.TabIndex = 32
        ' 
        ' txtStaffID
        ' 
        txtStaffID.Location = New Point(62, 100)
        txtStaffID.Name = "txtStaffID"
        txtStaffID.Size = New Size(100, 23)
        txtStaffID.TabIndex = 33
        ' 
        ' btnUpdateStaffInfo
        ' 
        btnUpdateStaffInfo.Location = New Point(259, 475)
        btnUpdateStaffInfo.Name = "btnUpdateStaffInfo"
        btnUpdateStaffInfo.Size = New Size(99, 63)
        btnUpdateStaffInfo.TabIndex = 34
        btnUpdateStaffInfo.Text = "UPDATE STAFF INFORMATION"
        btnUpdateStaffInfo.UseVisualStyleBackColor = True
        ' 
        ' frmStaff
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1088, 640)
        Controls.Add(btnUpdateStaffInfo)
        Controls.Add(txtStaffID)
        Controls.Add(dtpHireDate)
        Controls.Add(cbPosition)
        Controls.Add(lblPosition)
        Controls.Add(lblStaffList)
        Controls.Add(txtContactNumber)
        Controls.Add(lblContactNumber)
        Controls.Add(lblHireDate)
        Controls.Add(cbDesignation)
        Controls.Add(lblDesignation)
        Controls.Add(txtFirstName)
        Controls.Add(txtMiddleName)
        Controls.Add(txtLastName)
        Controls.Add(lblFirstName)
        Controls.Add(lblMiddleName)
        Controls.Add(lblLastName)
        Controls.Add(btnRemoveStaffMember)
        Controls.Add(btnAddStaffMember)
        Controls.Add(lblSelectStaffID)
        Controls.Add(btnReturn)
        Controls.Add(dgvStaffInformation)
        Name = "frmStaff"
        Text = "STAFF INFORMATION"
        CType(dgvStaffInformation, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvStaffInformation As DataGridView
    Friend WithEvents btnReturn As Button
    Friend WithEvents lblSelectStaffID As Label
    Friend WithEvents btnAddStaffMember As Button
    Friend WithEvents btnRemoveStaffMember As Button
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblMiddleName As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblDesignation As Label
    Friend WithEvents cbDesignation As ComboBox
    Friend WithEvents lblHireDate As Label
    Friend WithEvents txtContactNumber As TextBox
    Friend WithEvents lblContactNumber As Label
    Friend WithEvents lblStaffList As Label
    Friend WithEvents lblPosition As Label
    Friend WithEvents cbPosition As ComboBox
    Friend WithEvents dtpHireDate As DateTimePicker
    Friend WithEvents txtStaffID As TextBox
    Friend WithEvents btnUpdateStaffInfo As Button
End Class
