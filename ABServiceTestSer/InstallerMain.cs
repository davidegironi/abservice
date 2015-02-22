using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;

namespace AB.ServiceTest.Service.Test
{
    [RunInstaller(true)]
    public partial class InstallerMain : AB.Service.ABServiceInstaller
    {
        public InstallerMain()
        {
            InitInstaller(System.Reflection.Assembly.GetExecutingAssembly().GetName().Name.ToString());

            InitializeComponent();
        }
    }
}
