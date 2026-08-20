using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace L3_LD_L18
{
    public partial class Form1 : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Handles main button click event.
        /// </summary>
        /// <param name="sender">Event sender</param>
        /// <param name="e">Event arguments</param>
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!FileUploadDrivers.HasFile)
            {
                LabelDriversError.Text = "Please select drivers file";
                return;
            }

            if (!FileUploadCars.HasFile)
            {
                LabelCarsError.Text = "Please select cars file";
                return;
            }


            var drivers = InOutUtils.ReadDrivers(FileUploadDrivers.PostedFile.InputStream);
            var cars = InOutUtils.ReadCars(FileUploadCars.PostedFile.InputStream);


            FillTable(TableDrivers, drivers, "Drivers");
            FillTable(TableCars, cars, "Cars");

            string resultsPath = Server.MapPath("App_Data/Results.txt");
            File.Delete(resultsPath);


            var taxis = TaskUtils.FindTaxis(drivers, cars);

            int m1 = int.Parse(TextBoxM1.Text);
            int m2 = int.Parse(TextBoxM2.Text);

            if (m2 < m1)
            {
                LabelError.Text = "Max age cannot be lower than Min age.";
                return;
            }
            else if (m1 < 0 || m1 > 100)
            {
                LabelError.Text = "Min age entered incorrectly";
                return;
            }
            else if (m2 < 0 || m2 > 100)
            {
                LabelError.Text = "Max age entered incorrectly";
                return;
            }
            else
            {
                LabelError.Text = "";
            }

            var filteredTaxis = TaskUtils.FilterTaxisByAge(taxis, m1, m2);
            filteredTaxis.Sort();

            var uniqueManufacturers = TaskUtils.GetUniqueManufacturers(filteredTaxis);

            Car maxCar = TaskUtils.FindMostExploitedCar(cars);
            Driver driverOfMax = TaskUtils.FindDriverOfCar(drivers, maxCar.CarNumbers);


            InOutUtils.Print(resultsPath, drivers, "Drivers");
            InOutUtils.Print(resultsPath, cars, "Cars");
            InOutUtils.Print(resultsPath, filteredTaxis, "Filtered Taxis");

            InOutUtils.PrintUniqueManufacturers(resultsPath, uniqueManufacturers, "Unique Manufacturers");
            InOutUtils.PrintMostExploited(resultsPath, maxCar, driverOfMax, "Most Exploited Car Info");


            TableTaxis.Rows.Clear();
            TableUnique.Rows.Clear();
            TableMostUsed.Rows.Clear();

            FillTable(TableTaxis, filteredTaxis, "Filtered Taxis");
            FillStringTable(TableUnique, uniqueManufacturers);


            TableRow header = new TableRow();

            header.Cells.Add(new TableHeaderCell { Text = "Most Exploited Car" });
            header.Cells.Add(new TableHeaderCell { Text = "Driver" });

            TableMostUsed.Rows.Add(header);

            TableRow row = new TableRow();

            TableCell carCell = new TableCell
            {
                Text = $"{maxCar.Manufacturer} {maxCar.Model} {maxCar.CarNumbers}"
            };

            TableCell driverCell = new TableCell
            {
                Text = $"{driverOfMax.FirstName} {driverOfMax.LastName}"
            };

            row.Cells.Add(carCell);
            row.Cells.Add(driverCell);

            TableMostUsed.Rows.Add(row);
        }

        /// <summary>
        /// Fills a table with formatted data from a generic list.
        /// </summary>
        /// <typeparam name="T">Type implementing IFormattable</typeparam>
        /// <param name="table">Table to fill</param>
        /// <param name="list">Data list</param>
        /// <param name="title">Table title</param>
        private void FillTable<T>(Table table, IEnumerable<T> list, string title = null) where T : IFormattable
        {
            table.Rows.Clear();
            if (!string.IsNullOrWhiteSpace(title))
            {
                TableRow titleRow = new TableRow();

                TableCell titleCell = new TableCell
                {
                    Text = $"<b>{title}</b>",
                    ColumnSpan = 20,
                    HorizontalAlign = HorizontalAlign.Center
                };

                titleRow.Cells.Add(titleCell);
                table.Rows.Add(titleRow);
            }

            bool headerAdded = false;

            foreach (var item in list)
            {
                if (!headerAdded)
                {
                    TableRow headerRow = new TableRow();

                    string[] headers = item.Header.Split('|');

                    foreach (string h in headers)
                    {
                        if (!string.IsNullOrWhiteSpace(h))
                        {
                            headerRow.Cells.Add(new TableHeaderCell
                            {
                                Text = h.Trim()
                            });
                        }
                    }

                    table.Rows.Add(headerRow);
                    headerAdded = true;
                }

                TableRow row = new TableRow();
                string[] values = item.ToString().Split('|');

                foreach (string v in values)
                {
                    if (!string.IsNullOrWhiteSpace(v))
                    {
                        row.Cells.Add(new TableCell
                        {
                            Text = v.Trim()
                        });
                    }
                }

                table.Rows.Add(row);
            }
        }

        /// <summary>
        /// Fills a simple one-column table with string values.
        /// </summary>
        /// <param name="table">table</param>
        /// <param name="list">List of strings</param>
        private void FillStringTable(Table table, LinkList<string> list)
        {
            table.Rows.Clear();

            TableRow header = new TableRow();
            header.Cells.Add(new TableHeaderCell { Text = "Unique Manufacturers" });
            table.Rows.Add(header);

            foreach (string item in list)
            {
                TableRow row = new TableRow();
                row.Cells.Add(new TableCell { Text = item });
                table.Rows.Add(row);
            }
        }
    }
}