using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using System.IO;
using System.Text;

namespace BD_P.Analitic
{
    public partial class analitic_graphic : Window
    {
        private List<HikeData> dataList;
        private string chartType;

        public analitic_graphic(List<HikeData> data, string chartType)
        {
            InitializeComponent();
            this.dataList = data;
            this.chartType = chartType;

            BuildChart();
        }

        private void BuildChart()
        {
            var plotModel = new PlotModel
            {
                Title = chartType,
                TitleFontSize = 16,
                Background = OxyColors.White
            };

            switch (chartType)
            {
                case "Количество по территориям":
                    BuildTerritoryChart(plotModel);
                    break;
                case "Длительность работ":
                    BuildDurationChart(plotModel);
                    break;
                case "Погодные условия":
                    BuildWeatherChart(plotModel);
                    break;
                case "Гамма-излучение по маршрутам":
                    BuildGammaRadiationChart(plotModel);
                    break;
                case "Доза облучения по маршрутам":
                    BuildExposureDoseChart(plotModel);
                    break;
                default:
                    BuildTerritoryChart(plotModel);
                    break;
            }

            PlotView.Model = plotModel;

            txtTitle.Text = $"Аналитика: {chartType}";
            txtSubtitle.Text = $"Всего записей: {dataList.Count}";
        }

        private void BuildTerritoryChart(PlotModel model)
        {
            var territoryCount = dataList
                .GroupBy(d => d.Territory)
                .Select(g => new { Territory = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList();

            var series = new BarSeries
            {
                Title = "Количество работ",
                FillColor = OxyColors.SteelBlue,
                StrokeColor = OxyColors.DarkBlue,
                StrokeThickness = 1
            };

            var categories = new List<string>();
            foreach (var item in territoryCount)
            {
                series.Items.Add(new BarItem { Value = item.Count });
                categories.Add(item.Territory);
            }

            model.Series.Add(series);

            var categoryAxis = new CategoryAxis
            {
                Title = "Территории",
                Position = AxisPosition.Left
            };

            foreach (var category in categories)
            {
                categoryAxis.Labels.Add(category);
            }

            model.Axes.Add(categoryAxis);

            model.Axes.Add(new LinearAxis
            {
                Title = "Количество работ",
                Position = AxisPosition.Bottom,
                Minimum = 0
            });
        }

        private void BuildDurationChart(PlotModel model)
        {
            var sortedData = dataList.OrderBy(d => d.StartDate).ToList();

            var series = new BarSeries
            {
                Title = "Длительность работ (дни)",
                FillColor = OxyColors.Crimson,
                StrokeColor = OxyColors.DarkRed,
                StrokeThickness = 1
            };

            var categories = new List<string>();
            for (int i = 0; i < sortedData.Count; i++)
            {
                int duration = (int)Math.Round(sortedData[i].Duration, MidpointRounding.AwayFromZero);
                series.Items.Add(new BarItem { Value = duration });
                categories.Add($"Работа #{i + 1}");
            }

            model.Series.Add(series);

            var categoryAxis = new CategoryAxis
            {
                Title = "Номер работы",
                Position = AxisPosition.Left,
                Angle = 0
            };

            foreach (var category in categories)
            {
                categoryAxis.Labels.Add(category);
            }

            model.Axes.Add(categoryAxis);

            model.Axes.Add(new LinearAxis
            {
                Title = "Длительность (дни)",
                Position = AxisPosition.Bottom,
                Minimum = 0
            });
        }

        private void BuildWeatherChart(PlotModel model)
        {
            var weatherCount = dataList
                .GroupBy(d => d.WeatherCondition)
                .Select(g => new { Weather = g.Key, Count = g.Count() })
                .ToList();

            var total = weatherCount.Sum(x => x.Count);

            var series = new PieSeries
            {
                StrokeThickness = 1.0,
                InsideLabelPosition = 0.6,
                AngleSpan = 360,
                StartAngle = 0
            };

            var colors = new[] {
                OxyColors.SteelBlue, OxyColors.SeaGreen, OxyColors.Orange,
                OxyColors.Purple, OxyColors.Crimson, OxyColors.Teal
            };

            for (int i = 0; i < weatherCount.Count; i++)
            {
                var slice = new PieSlice($"{weatherCount[i].Weather} ({weatherCount[i].Count})", weatherCount[i].Count)
                {
                    Fill = colors[i % colors.Length],
                    IsExploded = false
                };
                series.Slices.Add(slice);
            }

            model.Series.Add(series);
            model.Title += $" (Всего: {total})";
            model.Axes.Clear();
        }

        private void BuildGammaRadiationChart(PlotModel model)
        {
            // Фильтруем только территории с ненулевыми измерениями
            var territoryRadiation = dataList
                .Where(d => d.GammaRadiation > 0) // Только положительные значения
                .GroupBy(d => d.Territory)
                .Select(g => new { Territory = g.Key, AvgGamma = g.Average(x => x.GammaRadiation) })
                .OrderByDescending(g => g.AvgGamma)
                .ToList();

            // Если нет данных с измерениями, показываем сообщение
            if (territoryRadiation.Count == 0)
            {
                model.Title = "Нет данных о гамма-излучении";
                return;
            }

            var series = new BarSeries
            {
                Title = "Среднее гамма-излучение",
                FillColor = OxyColors.Orange,
                StrokeColor = OxyColors.DarkOrange,
                StrokeThickness = 1
            };

            var categories = new List<string>();
            foreach (var item in territoryRadiation)
            {
                series.Items.Add(new BarItem { Value = item.AvgGamma });
                categories.Add(item.Territory);
            }

            model.Series.Add(series);

            var categoryAxis = new CategoryAxis
            {
                Title = "Территории",
                Position = AxisPosition.Left
            };

            foreach (var category in categories)
            {
                categoryAxis.Labels.Add(category);
            }

            model.Axes.Add(categoryAxis);

            model.Axes.Add(new LinearAxis
            {
                Title = "Гамма-излучение (мкЗв/ч)",
                Position = AxisPosition.Bottom,
                Minimum = 0
            });
        }
        private void BuildExposureDoseChart(PlotModel model)
        {
            // Группируем данные по территориям и вычисляем среднюю дозу облучения
            var territoryDose = dataList
                .GroupBy(d => d.Territory)
                .Select(g => new { Territory = g.Key, AvgDose = g.Average(x => x.ExposureDoseRate) })
                .OrderByDescending(g => g.AvgDose)
                .ToList();

            var series = new BarSeries
            {
                Title = "Средняя доза облучения",
                FillColor = OxyColors.Crimson,
                StrokeColor = OxyColors.DarkRed,
                StrokeThickness = 1
            };

            var categories = new List<string>();
            foreach (var item in territoryDose)
            {
                series.Items.Add(new BarItem { Value = item.AvgDose });
                categories.Add(item.Territory);
            }

            model.Series.Add(series);

            var categoryAxis = new CategoryAxis
            {
                Title = "Территории",
                Position = AxisPosition.Left
            };

            foreach (var category in categories)
            {
                categoryAxis.Labels.Add(category);
            }

            model.Axes.Add(categoryAxis);

            model.Axes.Add(new LinearAxis
            {
                Title = "Доза облучения (мкЗв/ч)",
                Position = AxisPosition.Bottom,
                Minimum = 0
            });
        }

        private void SaveGraph_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "PNG Image|*.png",
                Title = "Сохранить график",
                FileName = $"График_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    using (var stream = File.Create(dialog.FileName))
                    {
                        var exporter = new OxyPlot.Wpf.PngExporter { Width = 800, Height = 600 };
                        exporter.Export(PlotView.Model, stream);
                    }
                    MessageBox.Show("График сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportData_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV файл|*.csv",
                Title = "Экспортировать данные",
                FileName = $"Данные_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("ID;Территория;ФИО;Дата старта;Дата конца;Погода;Длительность(дни);Гамма-излучение;Доза облучения");

                    foreach (var item in dataList)
                    {
                        int duration = (int)Math.Round(item.Duration, MidpointRounding.AwayFromZero);
                        sb.AppendLine($"{item.Id};{item.Territory};{item.FullName};{item.StartDate:dd.MM.yyyy};{item.EndDate:dd.MM.yyyy};{item.WeatherCondition};{duration};{item.GammaRadiation:F3};{item.ExposureDoseRate:F3}");
                    }

                    File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Данные экспортированы!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}