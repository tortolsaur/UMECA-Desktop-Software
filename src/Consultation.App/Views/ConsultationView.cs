using Consultation.App.Services;
using Consultation.App.Views.Controls.ConsultationManagement;
using Consultation.App.Views.IViews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Consultation.App.ConsultationManagement
{
    public partial class ConsultationView : UserControl, IConsultationView, IChildView
    {
        public event EventHandler ShowActiveEvent;
        public event EventHandler ShowArchivedEvent;
        public event EventHandler RefreshConsultationsEvent;
        public event EventHandler<ConsultationData> ArchiveRequested;
        public event EventHandler<ConsultationData> RestoreRequested;
        public event EventHandler<ConsultationData> DeleteRequested;

        public UserControl AsUserControl => this;

        private readonly List<ConsultationCard> activeCards = new();
        private readonly List<ArchiveCard> archivedCards = new();

        public ConsultationView()
        {
            InitializeComponent();

            // Subscribe to consultation service events
            ConsultationService.Instance.ConsultationsChanged += OnConsultationsChanged;

            // Set default selected tab
            MovePanelIndicatorToConsultation();
            CenterCards();

            WindowPanelConsultation.SizeChanged += (s, e) => CenterCards();

            btnConsultation.Click += async (s, e) =>
            {
                MovePanelIndicatorToConsultation();
                SetActiveTab(isConsultation: true);
                await LoadActiveConsultationsFromService();
            };

            btnArchive.Click += async (s, e) =>
            {
                MovePanelIndicatorToArchive();
                SetActiveTab(isConsultation: false);
                await LoadArchivedConsultationsFromService();
            };

            btnRefresh.Click += btnRefresh_Click;
        }

        private async void OnConsultationsChanged(object sender, EventArgs e)
        {
            // Refresh the current view when consultations change
            if (LabelHeader.Text == "Active Consultations")
            {
                await LoadActiveConsultationsFromService();
            }
            else if (LabelHeader.Text == "Archived Consultations")
            {
                await LoadArchivedConsultationsFromService();
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            if (LabelHeader.Text == "Active Consultations")
            {
                await LoadActiveConsultationsFromService();
            }
            else
            {
                await LoadArchivedConsultationsFromService();
            }
        }

        private async Task LoadActiveConsultationsFromService()
        {
            try
            {
                var consultations = await ConsultationService.Instance.GetActiveConsultations();
                LoadActiveConsultations(consultations);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadActiveConsultationsFromService Error: {ex.Message}");
                MessageBox.Show(
                    "An error occurred while loading active consultations. Please try again.",
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadArchivedConsultationsFromService()
        {
            try
            {
                var consultations = await ConsultationService.Instance.GetArchivedConsultations();
                LoadArchivedConsultations(consultations);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LoadArchivedConsultationsFromService Error: {ex.Message}");
                MessageBox.Show(
                    "An error occurred while loading archived consultations. Please try again.",
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void LoadActiveConsultations(List<ConsultationData> consultations)
        {
            LabelHeader.Text = "Active Consultations";
            ClearCards();

            foreach (var data in consultations.Distinct())
            {
                var card = new ConsultationCard(data);
                card.ArchiveRequested += (s, e) => ArchiveRequested?.Invoke(this, data);
                card.DeleteRequested += (s, e) => DeleteRequested?.Invoke(this, data);
                CenterCard(card);
                activeCards.Add(card);
                WindowPanelConsultation.Controls.Add(card);
            }
        }

        public void LoadArchivedConsultations(List<ConsultationData> consultations)
        {
            LabelHeader.Text = "Archived Consultations";
            ClearCards();

            foreach (var data in consultations)
            {
                var card = new ArchiveCard { Data = data };
                card.RestoreClicked += (s, e) => RestoreRequested?.Invoke(this, data);
                CenterCard(card);
                archivedCards.Add(card);
                WindowPanelConsultation.Controls.Add(card);
            }
        }

        private void ClearCards()
        {
            foreach (var card in activeCards)
                WindowPanelConsultation.Controls.Remove(card);
            activeCards.Clear();

            foreach (var card in archivedCards)
                WindowPanelConsultation.Controls.Remove(card);
            archivedCards.Clear();
        }

        public void SwitchToArchivedView()
        {
            // Just move the underline, don't trigger the event
            // The presenter will call LoadArchivedConsultations directly
            MovePanelIndicatorToArchive();
            SetActiveTab(isConsultation: false);
        }

        public void SwitchToActiveView()
        {
            // Just move the underline, don't trigger the event
            // The presenter will call LoadActiveConsultations directly
            MovePanelIndicatorToConsultation();
            SetActiveTab(isConsultation: true);
        }

        private void MovePanelIndicatorToConsultation()
        {
            if (panel1 == null) return;

            panel1.Location = new System.Drawing.Point(21, 61);
            panel1.Visible = true;
            panel1.BringToFront();
        }

        private void MovePanelIndicatorToArchive()
        {
            if (panel1 == null) return;

            panel1.Location = new System.Drawing.Point(165, 61);
            panel1.Visible = true;
            panel1.BringToFront();
        }

        private void SetActiveTab(bool isConsultation)
        {
            var activeColor = System.Drawing.Color.FromArgb(190, 0, 2);
            var inactiveColor = System.Drawing.Color.FromArgb(86, 93, 109);

            btnConsultation.ForeColor = isConsultation ? activeColor : inactiveColor;
            btnArchive.ForeColor = isConsultation ? inactiveColor : activeColor;
        }

        private void CenterCards()
        {
            foreach (Control card in WindowPanelConsultation.Controls)
            {
                CenterCard(card);
            }
        }

        private void CenterCard(Control card)
        {
            if (card == null || WindowPanelConsultation == null) return;

            var availableWidth = WindowPanelConsultation.ClientSize.Width;
            var targetWidth = Math.Min(1110, availableWidth);
            if (card.Width != targetWidth)
            {
                card.Width = targetWidth;
            }

            var leftMargin = Math.Max((availableWidth - targetWidth) / 2, 0);
            card.Margin = new Padding(leftMargin, card.Margin.Top, leftMargin, card.Margin.Bottom);
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
