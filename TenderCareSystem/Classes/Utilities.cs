using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.ComponentModel;

namespace TenderCareSystem.Classes
{
    class Utilities
    {
        #region Variable Declaration

        public static string Argument = "admin";
        private static string osname = string.Empty;
        //public static bool isRedrawn;
        private static System.Windows.Forms.Timer dispatcherTimer;

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr proc, int min, int max);

        #endregion

        #region Properties

        /// <summary>
        ///     Gets or sets the name of the os.
        /// </summary>
        /// <value>The name of the os.</value>
        public static string OsName
        {
            get
            {
                if (String.Compare(osname, String.Empty, false) == 0)
                    osname = GetOSName();
                return osname;
            }
            set { osname = value; }
        }

        
        #endregion

        #region Methods For MemoryFootPrint

        /// <summary>
        ///     Trims memory footprint to the actual aquired memory at a particular point in time.
        /// </summary>
        private static void RefreshMemoryFootprint(int cleanUpThresholdInMBs = 25)
        {
            try
            {
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    // Process.GetCurrentProcess().ProcessName could have been used but using instance name 
                    // is more safe as we will get it from processid which is always unique
                    string instanceName = GetCurrentProcessInstance();
                    string categoryName = "Process";
                    string counterName = OsName == "XP" || OsName == "2k3" ? "Working Set" : "Working Set - Private";

                    int cleanupThresholdInMegaBytes = 1024 * 1024 * cleanUpThresholdInMBs;

                    using (var pc = new PerformanceCounter(categoryName, counterName, instanceName))
                    {
                        if (pc.RawValue > cleanupThresholdInMegaBytes)
                        {
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
                            //EmptyWorkingSet(System.Diagnostics.Process.GetProcessesByName("BGClient.exe").Handle);
                            //K32EmptyWorkingSet()
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        ///     Gets the current process instance.
        /// </summary>
        /// <returns></returns>
        private static string GetCurrentProcessInstance()
        {
            int pid = Process.GetCurrentProcess().Id;
            var pct = new PerformanceCounterCategory("Process");

            string[] instances = pct.GetInstanceNames();
            foreach (string instance in instances)
            {
                using (var pc = new PerformanceCounter("Process",
                                                       "ID Process", instance, true))
                {
                    var val = (int)pc.RawValue;
                    if (val == pid)
                    {
                        return instance;
                    }
                }
            }
            throw new Exception("Instance not found for the process. It may just have been aborted");
        }

        /// <summary>
        ///     Starts the memory foot print monitor.
        /// </summary>
        /// <param name="waitSecondsForEachRun">The wait seconds for each run.</param>
        /// <param name="memoryThreshold">The memory threshold.</param>
        public static void StartMemoryFootPrintMonitor(int waitSecondsForEachRun = 10, int memoryThreshold = 25)
        {
            if (dispatcherTimer != null)
                return; //footprint monitor is already running

            dispatcherTimer = new System.Windows.Forms.Timer(); //new DispatcherTimer(DispatcherPriority.Background);
            dispatcherTimer.Interval = waitSecondsForEachRun;
            dispatcherTimer.Tick -= (s, e) => { dispatcherTimer_Tick(memoryThreshold); };
            dispatcherTimer.Tick += (s, e) => { dispatcherTimer_Tick(memoryThreshold); };
            dispatcherTimer.Start();
        }

        /// <summary>
        ///     Dispatchers the timer_ tick.
        /// </summary>
        /// <param name="memoryThreshold">The memory threshold.</param>
        private static void dispatcherTimer_Tick(int memoryThreshold)
        {
            RefreshMemoryFootprintInBackground(false, memoryThreshold);
        }

        /// <summary>
        ///     Stops the timer.
        /// </summary>
        private static void StopTimer()
        {
            if (dispatcherTimer != null)
                dispatcherTimer.Stop();
        }

        /// <summary>
        ///     Starts the timer.
        /// </summary>
        private static void StartTimer()
        {
            if (dispatcherTimer != null)
                dispatcherTimer.Start();
        }

        /// <summary>
        ///     Restarts the timer.
        /// </summary>
        private static void RestartTimer()
        {
            StopTimer();
            StartTimer();
        }

        /// <summary>
        ///     Refreshes the memory footprint in background.
        /// </summary>
        /// <param name="restartTimer">
        ///     if set to <c>true</c> [restart timer].
        /// </param>
        /// <param name="memoryThreshold">The memory threshold.</param>
        public static void RefreshMemoryFootprintInBackground(bool restartTimer, int memoryThreshold = 25)
        {
            var worker = new BackgroundWorker();

            //restart timer to skip another occurence of refreshmemory from dispatcher timer which might run it next second.
            if (restartTimer)
            {
                RestartTimer();
                worker.DoWork +=
                    (workerSender, ea) => SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
            }
            else
                worker.DoWork += (workerSender, ea) => RefreshMemoryFootprint(memoryThreshold);

            worker.RunWorkerAsync();
        }

        ///     Gets the name of the OS.
        /// </summary>
        /// <returns></returns>
        public static string GetOSName()
        {
            OperatingSystem os = Environment.OSVersion;
            string osName = String.Empty;

            switch (os.Platform)
            {
                case PlatformID.Win32NT:
                    switch (os.Version.Major)
                    {
                        case 5:
                            if (os.Version.Minor == 1)
                                osName = "XP";
                            else if (os.Version.Minor == 2)
                                osName = "2k3";
                            break;
                        case 6:
                            if (os.Version.Minor == 0)
                                osName = "Vista";
                            else if (os.Version.Minor == 1)
                                osName = "7";
                            else if (os.Version.Minor == 2)
                                osName = "8";
                            break;
                    }
                    break;
            }
            return osName;
        }
        #endregion
    }
}
