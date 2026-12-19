using System;

namespace WindowsFormsApp
{


    partial class BANKDataSet
    {
    }
}

namespace WindowsFormsApp.BANKDataSetTableAdapters {


    public partial class CustomerTableAdapter
    {
        internal void InsertCustomer(long sSN, string name, string city, string country, int p_O_Box, int zip_code)
        {
            // The generated TableAdapter exposes the database insert command
            // using string parameters because those are the column types in
            // the data source schema.
            this.Insert(
                sSN.ToString(System.Globalization.CultureInfo.InvariantCulture),
                name,
                city,
                country,
                p_O_Box.ToString(System.Globalization.CultureInfo.InvariantCulture),
                zip_code.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
