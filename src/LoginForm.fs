module StudentGrades.LoginForm

open System.Drawing
open System.Windows.Forms
open StudentGrades.Models

/// Shows the login window. Returns Some role if the user logged in, None if they closed it.
let show () : Role option =
    let result : Role option ref = ref None

    use form =
        new Form(
            Text = "Login - Student Grades",
            Width = 340,
            Height = 230,
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        )

    let lblUser = new Label(Text = "Username", Left = 20, Top = 25, AutoSize = true)
    let txtUser = new TextBox(Left = 100, Top = 22, Width = 190)
    let lblPass = new Label(Text = "Password", Left = 20, Top = 65, AutoSize = true)
    let txtPass = new TextBox(Left = 100, Top = 62, Width = 190, UseSystemPasswordChar = true)
    let btnLogin = new Button(Text = "Login", Left = 100, Top = 105, Width = 90)
    let lblHint =
        new Label(
            Text = "Demo: admin / admin123  or  viewer / viewer123",
            Left = 20,
            Top = 150,
            AutoSize = true,
            ForeColor = Color.Gray
        )

    btnLogin.Click.Add(fun _ ->
        match Auth.login txtUser.Text txtPass.Text with
        | Some role ->
            result.Value <- Some role
            form.DialogResult <- DialogResult.OK
            form.Close()
        | None ->
            MessageBox.Show("Wrong username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            |> ignore
            txtPass.Clear())

    form.AcceptButton <- btnLogin
    form.Controls.Add lblUser
    form.Controls.Add txtUser
    form.Controls.Add lblPass
    form.Controls.Add txtPass
    form.Controls.Add btnLogin
    form.Controls.Add lblHint

    form.ShowDialog() |> ignore
    result.Value
