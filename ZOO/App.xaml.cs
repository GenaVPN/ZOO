using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ZOO.Data;
using ZOO.Models;
using ZOO.Models.Product;
using ZOO.Services;


namespace ZOO
{
    public partial class App : Application
    {
        public DataStorage Storage { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Storage = new DataStorage();
            Storage.InitializeDatabase();
        }
    }
}
