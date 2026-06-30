using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiaoDienChinh
{
    public partial class NutTYT : UserControl
    {
        public FavoriteWordModel DisplayItem { get; private set; }
        public bool SelectedForDelete { get; private set; }
        public event EventHandler CheckBoxStateChanged;
        public NutTYT(FavoriteWordModel item)
        {
            InitializeComponent();
            DisplayItem = item;
            lblWord.Text = item.Word;
            lblPartOfSpeech.Text = $"({item.Type})";
            lblWordVI.Text = item.BriefDefinition;
            chkChon.Checked = item.IsSelectedForDeletion;
            chkChon.CheckedChanged += chkChon_CheckedChanged;
        }
        private void chkChon_CheckedChanged(object sender, EventArgs e)
        {
            DisplayItem.IsSelectedForDeletion = chkChon.Checked;
            CheckBoxStateChanged?.Invoke(this, EventArgs.Empty);
            SelectedForDelete = chkChon.Checked;
        }
    }
}
