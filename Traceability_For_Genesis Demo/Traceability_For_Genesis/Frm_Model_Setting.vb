Imports System.Data.OleDb
Public Class Frm_Model_Setting
    Private Sub Frm_Model_Setting_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If ModuleParameterModel.ACTION = "SAVE" Then
            btn_save.Visible = True
            btn_save_edit.Visible = False
        Else
            btn_save.Visible = False
            btn_save_edit.Visible = True
        End If

        Call GetDDLLineGenesis()
        Call LoadSet()
    End Sub

    Private Sub GetDDLLineGenesis()

    End Sub


    Private Sub LoadSet()

        txt_model_no.Text = ModuleParameterModel.MODEL_NO
        txt_spec_no.Text = ModuleParameterModel.SPEC_NO
        txt_pallet_size.Text = ModuleParameterModel.PALLET_SIZE
        txt_des.Text = ModuleParameterModel.DESCRIPTION
        txt_line.Text = ModuleParameterModel.LINE
        txt_work_order.Text = ModuleParameterModel.WORK_ORDER
        txt_box.Text = ModuleParameterModel.TRAY_BOX
        txt_size.Text = ModuleParameterModel.TRAY_SIZE

        txt_serial_length_pk.Text = ModuleParameterModel.SERIAL_LENGTH_PACKET
        txt_prefix_start_pk.Text = ModuleParameterModel.PREFIX_START_PACKET
        txt_prefix_end_pk.Text = ModuleParameterModel.PREFIX_END_PACKET
        txt_prefix_spec_pk.Text = ModuleParameterModel.PREFIX_SPEC_PACKET

        txt_serial_length_l.Text = ModuleParameterModel.SERIAL_LENGTH_LEN
        txt_prefix_start_l.Text = ModuleParameterModel.PREFIX_START_LEN
        txt_prefix_end_l.Text = ModuleParameterModel.PREFIX_END_LEN
        txt_prefix_spec_l.Text = ModuleParameterModel.PREFIX_SPEC_LEN

        txt_serial_length.Text = ModuleParameterModel.SERIAL_LENGTH
        txt_prefix_start.Text = ModuleParameterModel.PREFIX_START_SERIAL
        txt_prefix_end.Text = ModuleParameterModel.PREFIX_END_SERIAL
        txt_prefix_spec.Text = ModuleParameterModel.PREFIX_SPEC_SERIAL

        txt_sequence_serial.Text = ModuleParameterModel.SEQ_SERIAL
        txt_sequence_packet.Text = ModuleParameterModel.SEQ_PACKET
        txt_sequence_len.Text = ModuleParameterModel.SEQ_LEN

    End Sub

    Private Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        ModuleParameterModel.Clear()
        Me.Close()
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click



        If txt_sequence_len.Text < 1 And txt_sequence_packet.Text < 1 Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับน้อยกว่า 1 ได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_len.Text = txt_sequence_packet.Text Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับซ้ำกันได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_len.Text = txt_sequence_serial.Text Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับซ้ำกันได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_packet.Text = txt_sequence_serial.Text Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับซ้ำกันได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_packet.Value = 0 Or txt_sequence_serial.Value = 0 Or txt_sequence_len.Value = 0 Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับเท่ากับ 0 ได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txt_model_no.Text) OrElse
           String.IsNullOrWhiteSpace(txt_spec_no.Text) OrElse
           String.IsNullOrWhiteSpace(txt_pallet_size.Text) OrElse
           String.IsNullOrWhiteSpace(txt_des.Text) OrElse
           String.IsNullOrWhiteSpace(txt_line.Text) OrElse
           String.IsNullOrWhiteSpace(txt_work_order.Text) OrElse
           String.IsNullOrWhiteSpace(txt_box.Text) OrElse
           String.IsNullOrWhiteSpace(txt_size.Text) OrElse
           String.IsNullOrWhiteSpace(txt_serial_length.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_spec.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_start.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_end.Text) OrElse
           String.IsNullOrWhiteSpace(txt_serial_length_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_spec_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_start_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_end_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_serial_length_l.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_spec_l.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_start_l.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_end_l.Text) Then

            MessageBox.Show("กรุณากรอกข้อมูลให้ครบ!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim pModelNo As String = txt_model_no.Text
        Dim pSpecNo As String = txt_spec_no.Text
        Dim pPalletsize As Integer = txt_pallet_size.Text
        Dim pDes As String = txt_des.Text
        Dim pLine As String = txt_line.Text
        Dim pWorkOrder As String = txt_work_order.Text
        Dim pBox As Integer = txt_box.Text
        Dim pSize As Integer = txt_size.Text

        Dim pSerialLengthPK As Integer = txt_serial_length_pk.Text
        Dim pPrefixSpecPK As String = txt_prefix_spec_pk.Text
        Dim pPrefixStartPK As Integer = txt_prefix_start_pk.Text
        Dim pPrefixEndPK As Integer = txt_prefix_end_pk.Text

        Dim pSerialLengthL As Integer = txt_serial_length_l.Text
        Dim pPrefixSpecL As String = txt_prefix_spec_l.Text
        Dim pPrefixStartL As Integer = txt_prefix_start_l.Text
        Dim pPrefixEndL As Integer = txt_prefix_end_l.Text

        Dim pSerialLength As Integer = txt_serial_length.Text
        Dim pPrefixSpecSerial As String = txt_prefix_spec.Text
        Dim pPrefixStartSerial As Integer = txt_prefix_start.Text
        Dim pPrefixEndSerial As Integer = txt_prefix_end.Text

        Dim pSeqSerial As Integer = txt_sequence_serial.Text
        Dim pSeqPacket As Integer = txt_sequence_packet.Text
        Dim pSeqLen As Integer = txt_sequence_len.Text



    End Sub

    Private Sub btn_save_edit_Click(sender As Object, e As EventArgs) Handles btn_save_edit.Click

        If txt_sequence_len.Text < 1 And txt_sequence_packet.Text < 1 Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับน้อยกว่า 1 ได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_len.Text = txt_sequence_packet.Text Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับซ้ำกันได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_len.Text = txt_sequence_serial.Text Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับซ้ำกันได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_packet.Text = txt_sequence_serial.Text Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับซ้ำกันได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf txt_sequence_packet.Value = 0 Or txt_sequence_serial.Value = 0 Or txt_sequence_len.Value = 0 Then
            MessageBox.Show("ไม่สามารถกำหนดลำดับเท่ากับ 0 ได้!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txt_model_no.Text) OrElse
           String.IsNullOrWhiteSpace(txt_spec_no.Text) OrElse
           String.IsNullOrWhiteSpace(txt_pallet_size.Text) OrElse
           String.IsNullOrWhiteSpace(txt_des.Text) OrElse
           String.IsNullOrWhiteSpace(txt_line.Text) OrElse
           String.IsNullOrWhiteSpace(txt_work_order.Text) OrElse
           String.IsNullOrWhiteSpace(txt_box.Text) OrElse
           String.IsNullOrWhiteSpace(txt_size.Text) OrElse
           String.IsNullOrWhiteSpace(txt_serial_length.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_spec.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_start.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_end.Text) OrElse
           String.IsNullOrWhiteSpace(txt_serial_length_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_spec_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_start_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_end_pk.Text) OrElse
           String.IsNullOrWhiteSpace(txt_serial_length_l.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_spec_l.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_start_l.Text) OrElse
           String.IsNullOrWhiteSpace(txt_prefix_end_l.Text) Then

            MessageBox.Show("กรุณากรอกข้อมูลให้ครบ!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim pModelNo As String = txt_model_no.Text
        Dim pSpecNo As String = txt_spec_no.Text
        Dim pPalletsize As Integer = txt_pallet_size.Text
        Dim pDes As String = txt_des.Text
        Dim pLine As String = txt_line.Text
        Dim pWorkOrder As String = txt_work_order.Text
        Dim pBox As Integer = txt_box.Text
        Dim pSize As Integer = txt_size.Text

        Dim pSerialLengthPK As Integer = txt_serial_length_pk.Text
        Dim pPrefixSpecPK As String = txt_prefix_spec_pk.Text
        Dim pPrefixStartPK As Integer = txt_prefix_start_pk.Text
        Dim pPrefixEndPK As Integer = txt_prefix_end_pk.Text

        Dim pSerialLengthL As Integer = txt_serial_length_l.Text
        Dim pPrefixSpecL As String = txt_prefix_spec_l.Text
        Dim pPrefixStartL As Integer = txt_prefix_start_l.Text
        Dim pPrefixEndL As Integer = txt_prefix_end_l.Text

        Dim pSerialLength As Integer = txt_serial_length.Text
        Dim pPrefixSpecSerial As String = txt_prefix_spec.Text
        Dim pPrefixStartSerial As Integer = txt_prefix_start.Text
        Dim pPrefixEndSerial As Integer = txt_prefix_end.Text

        Dim pSeqSerial As Integer = txt_sequence_serial.Text
        Dim pSeqPacket As Integer = txt_sequence_packet.Text
        Dim pSeqLen As Integer = txt_sequence_len.Text


    End Sub



    Private Sub btn_ifs_Click(sender As Object, e As EventArgs) Handles btn_ifs.Click
        Frm_Call_Model_Form_IFS.Show()
    End Sub


End Class