using DevExpress.DataAccess.ObjectBinding;

namespace DXApplication1
{
    public partial class ReportViewerForm : Form
    {
        public ReportViewerForm()
        {
            InitializeComponent();
            documentViewer1.DocumentSource = new Report();
        }
    }
}