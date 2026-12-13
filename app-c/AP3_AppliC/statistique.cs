using AP3_AppliC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AP3_AppliC
{
    public partial class statistique : Form
    {
        private Chart chartElevesParMois;
        private Chart chartForfaits;
        private Chart chartMoniteurs;
        public statistique()
        {
            InitializeComponent();
        }


        private void InitialiserStatistiques()
        {
            CreerGraphiqueElevesParMois();
            CreerGraphiqueForfaits();
            CreerGraphiqueMoniteurs();
        }

        private void CreerGraphiqueElevesParMois()
        {
            chartElevesParMois = new Chart();
            chartElevesParMois.Size = new Size(1040, 220); // Plus large pour 12 mois
            chartElevesParMois.Location = new Point(40, 20);
            chartElevesParMois.BackColor = Color.White;

            ChartArea chartArea = new ChartArea();
            chartArea.BackColor = Color.White;
            chartArea.AxisX.Title = "Mois";
            chartArea.AxisY.Title = "Nombre d'élèves";

            // Pour 12 mois, incliner les labels
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisX.LabelStyle.Font = new Font("Arial", 7);
            chartArea.AxisY.LabelStyle.Font = new Font("Arial", 8);

            chartElevesParMois.ChartAreas.Add(chartArea);

            Series series = new Series("Élèves inscrits");
            series.ChartType = SeriesChartType.Column;
            series.Color = Color.FromArgb(215, 43, 39);
            chartElevesParMois.Series.Add(series);

            chartElevesParMois.Titles.Add("Élèves inscrits par mois (12 derniers mois)");
            chartElevesParMois.Titles[0].Font = new Font("Arial", 10, FontStyle.Bold);

            this.Controls.Add(chartElevesParMois);
            chartElevesParMois.BringToFront();
            ChargerDonneesElevesParMois();
        }

        private void CreerGraphiqueForfaits()
        {
            chartForfaits = new Chart();
            chartForfaits.Size = new Size(350, 250);
            chartForfaits.Location = new Point(60, 260);
            chartForfaits.BackColor = Color.White;

            ChartArea chartArea = new ChartArea();
            chartArea.BackColor = Color.White;
            chartArea.Position.X = 0;
            chartArea.Position.Y = 15;
            chartArea.Position.Width = 70;
            chartArea.Position.Height = 85;
            chartArea.InnerPlotPosition.X = 5;
            chartArea.InnerPlotPosition.Y = 5;
            chartArea.InnerPlotPosition.Width = 90;
            chartArea.InnerPlotPosition.Height = 90;

            chartForfaits.ChartAreas.Add(chartArea);

            Series series = new Series("Forfaits");
            series.ChartType = SeriesChartType.Pie;
            series["PieLabelStyle"] = "Inside"; // Afficher les labels à l'intérieur des parts
            series["PieDrawingStyle"] = "SoftEdge";
            chartForfaits.Series.Add(series);

            // Légende à droite avec les noms des forfaits
            Legend legend = new Legend();
            legend.Docking = Docking.Right;
            legend.Font = new Font("Arial", 8, FontStyle.Regular);
            legend.IsTextAutoFit = true;
            legend.BackColor = Color.Transparent;

            chartForfaits.Legends.Add(legend);

            chartForfaits.Titles.Add("Répartition des forfaits choisis");
            chartForfaits.Titles[0].Font = new Font("Arial", 10, FontStyle.Bold);
            chartForfaits.Titles[0].Docking = Docking.Top;

            this.Controls.Add(chartForfaits);
            chartForfaits.BringToFront();

            ChargerDonneesForfaits();
        }

        private void CreerGraphiqueMoniteurs()
        {
            chartMoniteurs = new Chart();
            chartMoniteurs.Size = new Size(350, 250);
            chartMoniteurs.Location = new Point(710, 260);
            chartMoniteurs.BackColor = Color.White;

            ChartArea chartArea = new ChartArea();
            chartArea.BackColor = Color.White;
            chartArea.Position.X = 0;
            chartArea.Position.Y = 15;
            chartArea.Position.Width = 70;
            chartArea.Position.Height = 85;
            chartArea.InnerPlotPosition.X = 5;
            chartArea.InnerPlotPosition.Y = 5;
            chartArea.InnerPlotPosition.Width = 90;
            chartArea.InnerPlotPosition.Height = 90;
            chartMoniteurs.ChartAreas.Add(chartArea);

            Series series = new Series("Heures de conduite");
            series.ChartType = SeriesChartType.Pie;
            series["PieLabelStyle"] = "Inside";
            series["PieDrawingStyle"] = "SoftEdge";
            // Ne pas afficher le nom du moniteur dans le camembert, uniquement les heures et le pourcentage
            series.Label = "#VAL\n#PERCENT{P1}";
            series.IsValueShownAsLabel = true;
            series.LegendText = "#VALX"; // Afficher uniquement le nom du moniteur dans la légende
            chartMoniteurs.Series.Add(series);

            Legend legend = new Legend();
            legend.Docking = Docking.Right;
            legend.Font = new Font("Arial", 8, FontStyle.Regular);
            legend.IsTextAutoFit = true;
            legend.BackColor = Color.Transparent;
            chartMoniteurs.Legends.Add(legend);

            chartMoniteurs.Titles.Add("Répartition des heures de conduite par moniteur");
            chartMoniteurs.Titles[0].Font = new Font("Arial", 10, FontStyle.Bold);
            chartMoniteurs.Titles[0].Docking = Docking.Top;

            this.Controls.Add(chartMoniteurs);
            chartMoniteurs.BringToFront();

            ChargerDonneesMoniteurs();
        }








        private void ChargerDonneesElevesParMois()
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    chartElevesParMois.Series[0].Points.Clear();
                    chartElevesParMois.ChartAreas[0].AxisX.CustomLabels.Clear();

                    // Configuration visuelle
                    chartElevesParMois.ChartAreas[0].AxisX.Interval = 1;
                    chartElevesParMois.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
                    chartElevesParMois.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
                    chartElevesParMois.Series[0]["PointWidth"] = "0.5";
                    chartElevesParMois.Series[0].IsValueShownAsLabel = true;

                    // Boucle sur les 12 derniers mois
                    for (int i = 11; i >= 0; i--)
                    {
                        var dateRef = DateTime.Now.AddMonths(-i);
                        var debutMois = new DateOnly(dateRef.Year, dateRef.Month, 1);
                        var finMois = debutMois.AddMonths(1).AddDays(-1);
                        int nombreEleves = context.Inscrires
                            .Where(ins => ins.Dateinscription >= debutMois && ins.Dateinscription <= finMois)
                            .Count();
                        string labelMois = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(dateRef.Month) + " " + dateRef.Year;

                        // Ajouter le point avec un index numérique
                        chartElevesParMois.Series[0].Points.AddXY(11 - i, nombreEleves);

                        // Ajouter un CustomLabel pour l'axe X
                        chartElevesParMois.ChartAreas[0].AxisX.CustomLabels.Add(
                            11 - i - 0.5,
                            11 - i + 0.5,
                            labelMois,
                            1,
                            LabelMarkStyle.None,
                            GridTickTypes.TickMark
                        );
                    }

                    // Définir les bornes minimales et maximales de l'axe X
                    chartElevesParMois.ChartAreas[0].AxisX.Minimum = 0;
                    chartElevesParMois.ChartAreas[0].AxisX.Maximum = 11;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}");
            }
        }
        private void ChargerDonneesForfaits()
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    var forfaits = context.Inscrires
                        .Include(i => i.IdforfaitNavigation)
                        .GroupBy(i => i.IdforfaitNavigation.Libelleforfait)
                        .Select(g => new
                        {
                            Forfait = g.Key,
                            Nombre = g.Count()
                        })
                        .OrderByDescending(x => x.Nombre)
                        .ToList();

                    chartForfaits.Series[0].Points.Clear();

                    if (forfaits.Any())
                    {
                        // Calculer le total pour les pourcentages
                        int total = forfaits.Sum(f => f.Nombre);

                        foreach (var item in forfaits)
                        {
                            // Calculer le pourcentage
                            double pourcentage = (double)item.Nombre / total * 100;
                            string label = $"{item.Nombre} ({pourcentage:F0}%)";

                            // Ajouter le point avec le label formaté
                            chartForfaits.Series[0].Points.Add(new DataPoint(0, item.Nombre)
                            {
                                AxisLabel = item.Forfait,
                                LegendText = item.Forfait,
                                Label = label
                            });
                        }
                    }
                    else
                    {
                        // Données de démonstration
                        int totalDemo = 15 + 25 + 8;
                        chartForfaits.Series[0].Points.Add(new DataPoint(0, 15)
                        {
                            AxisLabel = "Forfait 20h",
                            LegendText = "Forfait 20h",
                            Label = $"15 ({((double)15 / totalDemo) * 100:F0}%)"
                        });
                        chartForfaits.Series[0].Points.Add(new DataPoint(0, 25)
                        {
                            AxisLabel = "Forfait 30h",
                            LegendText = "Forfait 30h",
                            Label = $"25 ({((double)25 / totalDemo) * 100:F0}%)"
                        });
                        chartForfaits.Series[0].Points.Add(new DataPoint(0, 8)
                        {
                            AxisLabel = "Forfait Intensif",
                            LegendText = "Forfait Intensif",
                            Label = $"8 ({((double)8 / totalDemo) * 100:F0}%)"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur statistiques forfaits : {ex.Message}");
                chartForfaits.Series[0].Points.Clear();
                int totalDemo = 15 + 25 + 8;
                chartForfaits.Series[0].Points.Add(new DataPoint(0, 15)
                {
                    AxisLabel = "Forfait 20h",
                    LegendText = "Forfait 20h",
                    Label = $"15 ({((double)15 / totalDemo) * 100:F0}%)"
                });
                chartForfaits.Series[0].Points.Add(new DataPoint(0, 25)
                {
                    AxisLabel = "Forfait 30h",
                    LegendText = "Forfait 30h",
                    Label = $"25 ({((double)25 / totalDemo) * 100:F0}%)"
                });
                chartForfaits.Series[0].Points.Add(new DataPoint(0, 8)
                {
                    AxisLabel = "Forfait Intensif",
                    LegendText = "Forfait Intensif",
                    Label = $"8 ({((double)8 / totalDemo) * 100:F0}%)"
                });
            }
        }

        private void ChargerDonneesMoniteurs()
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    // Regrouper par moniteur et compter le nombre de séances
                    var heuresParMoniteur = context.Conduires
                        .Include(c => c.IdmoniteurNavigation)
                        .GroupBy(c => new
                        {
                            c.IdmoniteurNavigation.Nommoniteur,
                            c.IdmoniteurNavigation.Prenommoniteur
                        })
                        .Select(g => new
                        {
                            Moniteur = g.Key.Nommoniteur + " " + g.Key.Prenommoniteur,
                            NombreHeures = g.Count() // 1 ligne = 1h de conduite
                        })
                        .OrderByDescending(x => x.NombreHeures)
                        .Take(5) // Top 5
                        .ToList();

                    chartMoniteurs.Series[0].Points.Clear();

                    if (heuresParMoniteur.Any())
                    {
                        foreach (var item in heuresParMoniteur)
                        {
                            // Raccourcir le nom si trop long
                            string nomCourt = item.Moniteur.Length > 15
                                ? item.Moniteur.Substring(0, 12) + "..."
                                : item.Moniteur;

                            chartMoniteurs.Series[0].Points.AddXY(nomCourt, item.NombreHeures);
                        }
                    }
                    else
                    {
                        // Données de test si aucune donnée réelle
                        chartMoniteurs.Series[0].Points.AddXY("Martin L.", 45);
                        chartMoniteurs.Series[0].Points.AddXY("Sophie D.", 38);
                        chartMoniteurs.Series[0].Points.AddXY("Pierre M.", 32);
                        chartMoniteurs.Series[0].Points.AddXY("Julie R.", 28);
                        chartMoniteurs.Series[0].Points.AddXY("Paul B.", 25);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur statistiques moniteurs : {ex.Message}");

                // Données de secours
                chartMoniteurs.Series[0].Points.Clear();
                chartMoniteurs.Series[0].Points.AddXY("Martin L.", 45);
                chartMoniteurs.Series[0].Points.AddXY("Sophie D.", 38);
                chartMoniteurs.Series[0].Points.AddXY("Pierre M.", 32);
                chartMoniteurs.Series[0].Points.AddXY("Julie R.", 28);
            }
        }






        private string GetNomMois(int numeroMois)
        {
            string[] mois = { "", "Jan", "Fév", "Mar", "Avr", "Mai", "Jun",
                             "Jul", "Aoû", "Sep", "Oct", "Nov", "Déc" };
            return mois[numeroMois];
        }

        private void statistique_Load(object sender, EventArgs e)
        {

            InitialiserStatistiques();

        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
