global using OpenHardwareMonitor.Hardware;
global using OpenHardwareMonitor.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Drawing;
namespace CpuMonitor
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //подгружаем визуальные стили приложения
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Создаём форму загрузки программы
            CpuGpuStartWindow start_control = new CpuGpuStartWindow();
            
            //показываем форму
            start_control.Show();

            //создаем форму основной программы и делаем по середине экрана
            CpuGpuMain cpuGpuMain = new CpuGpuMain(FormStartPosition.CenterScreen);

            //в событии load выполняем действия со второй формой
            cpuGpuMain.Load += (sender, e) => 
            {
                //выполняем дескриптор на закрытие формы в событии загрузки основной формы
                start_control.Invoke(new Action(() =>
                {
                    start_control.Close();
                    start_control.Dispose();
                }));
            };

            //показываем программу
            Application.Run(cpuGpuMain);

        }
    }
}
