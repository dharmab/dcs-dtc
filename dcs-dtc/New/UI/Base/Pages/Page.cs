namespace DTC.New.UI.Base.Pages
{
    public class Page : UserControl
    {
        public virtual string PageTitle
        {
            get { return ""; }
        }

        // Pages are only used after they are added to the main form.
        public MainForm MainForm
        {
            get { return (MainForm)this.ParentForm!; }
        }
    }
}
