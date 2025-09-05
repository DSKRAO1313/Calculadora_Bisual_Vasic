Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("Suma(+)")
        ComboBox1.Items.Add("Resta(-)")
        ComboBox1.Items.Add("Multiplicacion(*)")
        ComboBox1.Items.Add("Division(/)")
        ComboBox1.SelectedIndex = 0
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label1_Click_1(sender As Object, e As EventArgs) Handles label1.Click

    End Sub

    Private Sub Label1_Click_2(sender As Object, e As EventArgs) Handles label1.Click

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Txtbox1_TextChanged(sender As Object, e As EventArgs) Handles txtbox1.TextChanged

    End Sub

    Private Sub Txtbox2_TextChanged(sender As Object, e As EventArgs) Handles txtbox2.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Operaciones con decimales estan permitidos'
        Dim num1 As Double
        Dim num2 As Double
        Dim resultado As Double

        'Falla si textbox1' no tiene un numero
        If Not Double.TryParse(txtbox1.Text, num1) Then
            MessageBox.Show("El primer valor debe ser un numero.")
            Exit Sub
        End If

        'Falla si textbox2' no tiene un numero
        If Not Double.TryParse(txtbox2.Text, num2) Then
            MessageBox.Show("El segundo valor debe ser un numero.")
            Exit Sub
        End If

        'Determinar la operacion segun su indice'
        '
        '0:Suma
        '1:Resta 
        '2:Multiplicaciom
        '3:Division

        Select Case ComboBox1.SelectedIndex
            Case 0
                resultado = num1 + num2
            Case 1
                resultado = num1 + num2
            Case 2
                resultado = num1 * num2
            Case 3
                If num2 = 0 Then
                    MessageBox.Show("No se puede dividir entre cero.")
                    Exit Sub
                End If
                resultado = num1 / num2
            Case Else
                MessageBox.Show("seleccione una opcion valida")
                Exit Sub
        End Select

        'Usar Messagebox.Show para mostrar el resultado
        MessageBox.Show("El Resultado es: " & resultado.ToString())

    End Sub
End Class
