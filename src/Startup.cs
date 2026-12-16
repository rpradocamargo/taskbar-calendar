using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace TaskbarCalendar
{
    /// <summary>
    /// "Start with Windows".
    /// Store (MSIX) build: the package's StartupTask (declared in AppxManifest.xml), so Windows lists it under Startup apps.
    /// Plain exe: HKCU\...\Run with.
    /// WinRT is reached by reflection so the project builds without the Windows SDK metadata.
    /// </summary>
    static class Startup
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunName = "TaskbarCalendar";
        private const string TaskId = "TaskbarCalendarStartup";

        public enum State { On, Off, BlockedByUser, BlockedByPolicy }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetCurrentPackageFullName(ref int length, StringBuilder name);

        public static bool IsPackaged
        {
            get
            {
                try
                {
                    int len = 0;
                    return GetCurrentPackageFullName(ref len, null) != 15700; // APPMODEL_ERROR_NO_PACKAGE
                }
                catch { return false; }
            }
        }

        private static string ExePath { get { return System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName; } }

        /// <summary>Moves the "Start with Windows" entry made under the app's first name.</summary>
        public static void Adopt(string oldName)
        {
            using (var k = Registry.CurrentUser.OpenSubKey(RunKey, true))
            {
                if (k == null || k.GetValue(oldName) == null) return;
                k.SetValue(RunName, "\"" + ExePath + "\"");
                k.DeleteValue(oldName, false);
            }
        }

        public static State Get()
        {
            if (!IsPackaged)
            {
                using (var k = Registry.CurrentUser.OpenSubKey(RunKey))
                    return k != null && k.GetValue(RunName) != null ? State.On : State.Off;
            }
            return Map(TaskState(GetTask()));
        }

        public static State Set(bool on)
        {
            if (!IsPackaged)
            {
                using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (on) k.SetValue(RunName, "\"" + ExePath + "\"");
                    else k.DeleteValue(RunName, false);
                }
                return on ? State.On : State.Off;
            }
            var task = GetTask();
            var type = WinRT("Windows.ApplicationModel.StartupTask");
            if (on)
            {
                var state = Map(TaskState(task));
                if (state != State.Off) return state;
                var resultType = WinRT("Windows.ApplicationModel.StartupTaskState");
                return Map(Convert.ToInt32(Await(type.GetMethod("RequestEnableAsync").Invoke(task, null), resultType)));
            }
            type.GetMethod("Disable").Invoke(task, null);
            return Map(TaskState(task));
        }

        // StartupTaskState: Disabled 0, DisabledByUser 1, Enabled 2, DisabledByPolicy 3, EnabledByPolicy 4
        private static State Map(int state)
        {
            switch (state)
            {
                case 2: case 4: return State.On;
                case 1: return State.BlockedByUser;
                case 3: return State.BlockedByPolicy;
                default: return State.Off;
            }
        }

        private static int TaskState(object task)
        {
            return Convert.ToInt32(WinRT("Windows.ApplicationModel.StartupTask").GetProperty("State").GetValue(task, null));
        }

        private static object GetTask()
        {
            var type = WinRT("Windows.ApplicationModel.StartupTask");
            return Await(type.GetMethod("GetAsync", new[] { typeof(string) }).Invoke(null, new object[] { TaskId }), type);
        }

        private static Type WinRT(string name)
        {
            var t = Type.GetType(name + ", Windows, ContentType=WindowsRuntime", true);
            return t;
        }

        /// <summary>Waits on an IAsyncOperation&lt;T&gt; through System.Runtime.WindowsRuntime's AsTask.</summary>
        private static object Await(object operation, Type resultType)
        {
            var asm = Assembly.Load("System.Runtime.WindowsRuntime, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
            var ext = asm.GetType("System.WindowsRuntimeSystemExtensions", true);
            var asTask = ext.GetMethods().First(m => m.Name == "AsTask" && m.IsGenericMethodDefinition
                && m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType.Name == "IAsyncOperation`1");
            var task = (Task)asTask.MakeGenericMethod(resultType).Invoke(null, new[] { operation });
            task.Wait();
            return task.GetType().GetProperty("Result").GetValue(task, null);
        }
    }
}
