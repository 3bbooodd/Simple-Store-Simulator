module Program

open System
open System.Windows.Forms

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    use form = new Form()
    form.Text <- "Store Simulator"
    Application.Run(form)
    0
