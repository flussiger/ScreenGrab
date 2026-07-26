using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ScreenGrab;

public static class StartupManager
{
    private const string appName = "ScreenGrab";


    public static void Register()
	{
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", writable: true);
        if (key == null)
        {
            return;
        }

        if (key.GetValue(appName) == null)
        {
            key.SetValue(appName, Environment.ProcessPath!);
        }
    }
}
