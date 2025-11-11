using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TenderCareSystem.Forms;
using System.Diagnostics;
using System.Net.Mail;
using System.Net;

namespace TenderCareSystem
{
    static class Program
    {

        //public static Timer idleTimer = new Timer();
        //const int MinuteMicroseconds = 20000;
        //static Form f = new LoginForm();


        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());

            //Application.Run(new BackendUpdateForm());



            //Application.Idle += new EventHandler(Application_Idle);
            //idleTimer.Interval = MinuteMicroseconds;
            //idleTimer.Tick += Timedone;
            //idleTimer.Start();
            //Application.Run(new APITestForm());
            //commented by Umesh for testing

            //APITestForm obj = new APITestForm("", "", "");
            //obj.ShowDialog();

            //Application.Idle -= new EventHandler(Application_Idle);

        }

        //static private void Application_Idle(Object sender, EventArgs e)
        //{
        //    if (!idleTimer.Enabled)
        //        idleTimer.Start();
        //}

        //static private void TimeDone(Object sender, EventArgs e)
        //{
        //    idleTimer.Stop();
        //    MessageBox.Show("Auto Logoff");
            
        //}
    }    
}