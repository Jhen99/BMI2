Public Class Form1
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim FName As String
        Dim Age As Integer
        Dim PersonWeight As Double
        Dim PersonHeight As Double
        Dim Result As Double
        Dim Bmi As String

        FName = TextBox1.Text
        Age = TextBox2.Text
        PersonWeight = TextBox3.Text
        PersonHeight = TextBox4.Text

        Result = PersonWeight / (PersonHeight * PersonHeight)

        If Result < 18.5 Then
            Bmi = "Underweight"
        ElseIf Result < 25 Then
            Bmi = "Normal Weight"
        ElseIf Result < 30 Then
            Bmi = "Overweight"
        ElseIf Result < 35 Then
            Bmi = "Class I Obesity"
        ElseIf Result < 40 Then
            Bmi = "Class II Obesity"
        Else
            Bmi = "Class III Obesity"
        End If

        lblBMI.Text = "Name: " & FName & vbCrLf & "Age: " & Age & vbCrLf & "Your BMI: " & Result.ToString("F2") & vbCrLf & "You are classified as: " & Bmi

        If PersonHeight <= 0 Or PersonWeight <= 0 Then
            MessageBox.Show("Please enter height and weight.")
            Exit Sub
        End If

    End Sub

End Class
