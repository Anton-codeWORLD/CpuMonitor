using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CpuMonitor
{
    public partial class CpuGpuMain : Form
    {
        //конструктор принимающий настройку основной формы
        public CpuGpuMain(FormStartPosition centerScreen)
        {
          InitializeComponent();
        }

        //штатный конструктор
        public CpuGpuMain()
        {
         InitializeComponent();
        }

        /// <summary>
        /// Метод завершения работы всей программы и закрытие её
        /// </summary>
        public void CloseMethod() 
        {
          TimerCpu.Enabled = false;
          TimerGpu.Enabled = false;
          Application.Exit();
        }

        /// <summary>
        /// переменная вычисления шагов cpu
        /// </summary>
        private int step_cpu = 0;

        /// <summary>
        /// Объект Help формы
        /// </summary>
        AboutCpuGpuMonitor help_user = new AboutCpuGpuMonitor();

        /// <summary>
        /// Счётчик производительности процессора пользователя
        /// </summary>
        PerformanceCounter cpu_user = new PerformanceCounter("Processor", "% Processor Time", "_Total");

        /// <summary>
        /// Объект для считывания загрузки видеокарты
        /// </summary>
        Computer user_gpu = new Computer()
        {
            //указываем что мы хотим получить данные с видеокарты
            GPUEnabled = true
        };

        /// <summary>
        /// Переменная для отслеживания загрузки видеокарты
        /// </summary>
        private int gpuload_value;

        /// <summary>
        /// Окно заставки программы
        /// </summary>
        CpuGpuStartWindow startWindow = new CpuGpuStartWindow(); 

        /// <summary>
        /// Метод вычисления загрузки процессора и визуализация на экран
        /// </summary>
        public async void AddCpu(int step_item) 
        {
         //добавляем код в обработчик ошибок
            try 
            {
                // Ждем 500 миллисекунд для получения отклика изменения состояния процессора
                await Task.Delay(500);

                // Получаем дробное число с запятой
                float current_number = cpu_user.NextValue();

                // Округляем до целого числа для вывода
                int resultvalue = (int)current_number;

                StatusWork.Visible = true;
                StatusWork.ForeColor = Color.Blue;
                StatusWork.Text = $"Текущая загрузка процессора:";
                LabelProcent.Visible = true;
                LabelProcent.Text = $"{resultvalue}%";
                ProgressLoad.Visible = true;
                ProgressLoad.Value = resultvalue;

                if (ChartCpuGpu.Series["CPU"] == null) { return; }

                //если количество точек на экране больше чем 10, то мы удаляем первую точку
                if (ChartCpuGpu.Series["CPU"].Points.Count > 20)
                {
                    //удаляем первую первоначальную точку
                    ChartCpuGpu.Series["CPU"].Points.RemoveAt(0);

                    //меняем значение координаты x на исходное состояние и добавляем на график
                    for (int i = 0; i < ChartCpuGpu.Series["CPU"].Points.Count; i++)
                    {
                        ChartCpuGpu.Series["CPU"].Points[i].XValue = i + 1;
                    }
                }
                //создаём точку в конец списка
                if (resultvalue != 0)
                {
                    //выводим значение на экран
                    ChartCpuGpu.Series["CPU"].Points.AddXY(ChartCpuGpu.Series["CPU"].Points.Count + 1, resultvalue);
                }
            }
            catch(Exception ex)
            {
             //выходим из выполнения кода в случае ошибки
             return;
            }
        }

        /// <summary>
        /// Метод загрузки видеокарты, более медленнее работающий метод
        /// </summary>
        public void AddGpu()
        {
            StatusWork.Visible = true;
            StatusWork.ForeColor = Color.Green;
            StatusWork.Text = "Получаем данные видеокарты";
            LabelProcent.Visible = true;


            //открываем соединение с компьютером для получения данных
            user_gpu.Open();

            //считываем в общем смысле текущие данные компьютера
            foreach (IHardware hardware in user_gpu.Hardware)
            {
            //запускаем обновление данных
             hardware.Update();
            
            //обращаемся к коллекции сенсоров компьютера
            foreach (ISensor sensor in hardware.Sensors)
            {
            //если тип является загрузкой видеокарты то мы считываем данные
            if (sensor.SensorType == SensorType.Load)
            {
              //получаем общее значение value в типе doble и преобразуем в целое число int
              gpuload_value = (int)sensor.Value.GetValueOrDefault();

            //если количество точек на экране больше чем 20, то мы удаляем первую точку
            if (ChartCpuGpu.Series["GPU"].Points.Count > 20)
            {
              //удаляем первую точку
              ChartCpuGpu.Series["GPU"].Points.RemoveAt(0);

              //сбрасываем значение x на координату 0
              for (int i = 0; i < ChartCpuGpu.Series["GPU"].Points.Count; i++)
              {
                //двигаем координату x с нуля и дальше
                ChartCpuGpu.Series["GPU"].Points[i].XValue = i + 1;
              }
            }
             //закрыли соединение
             user_gpu.Close();

             //создаём точку в конец списка
            if (gpuload_value != -1)
            {
             //выводим значение на экран
             ChartCpuGpu.Series["GPU"].Points.AddXY(ChartCpuGpu.Series["GPU"].Points.Count + 1, gpuload_value);
            }
            }
            }
            }
            StatusWork.ForeColor = Color.Green;
            StatusWork.Visible = true;
            StatusWork.Text = "Загрузка видеокарты:";
            LabelProcent.Text = $"{gpuload_value}%";
            Task.Delay(200);
        }

        /// <summary>
        /// Событе загрузки программы и пред настройки программы
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CpuGpuMain_Load(object sender, EventArgs e)
        {
            //делаем статус невидимым по умолчанию
            StatusWork.Visible = false;
            //скрываем progressbar
            ProgressLoad.Visible = false;
            //скрываем label показа процентов загрузки
            LabelProcent.Visible = false;
        }

        /// <summary>
        /// Кнопка показа описания о программе
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AboutProgramm_Click(object sender, EventArgs e)
        {
          //показываем форму один раз и блокируем возможность создания бесконечных экземпляров
          help_user.ShowDialog();
        }

        /// <summary>
        /// Алгоритм мониторинга процессора
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void TimerCpu_Tick(object sender, EventArgs e)
        {
          //останавливаем таймер
          TimerCpu.Stop();
          TimerCpu.Enabled = false;
          //вызываем мониторинг
          AddCpu(step_cpu);
          //снова запускаем таймер
          TimerCpu.Enabled = true;
          TimerCpu.Start();
        }

        /// <summary>
        /// Событие закрытия формы и выключение замирения
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CpuGpuMain_FormClosing(object sender, FormClosingEventArgs e)
        {
          CloseMethod();
        }

        /// <summary>
        /// Кнопка обновления процессора
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonProcessor_Click(object sender, EventArgs e)
        {
         //проверяем label на наличие текста и то что он виден пользователю
         if (StatusWork.Text != "" && StatusWork.Visible == true) 
         {
           StatusWork.Text = "";
           StatusWork.Visible = false;
           ProgressLoad.Value = 0;
           ProgressLoad.Visible = false;
         }

         //если количество точек видеокарты не равны 0 то мы их удаляем для корректного вывода cpu
         if (ChartCpuGpu.Series["GPU"].Points.Count > 0) { ChartCpuGpu.Series["GPU"].Points.Clear(); }

         //Если таймер видеокарты включен то мы выключаем его и запускаем мониторинг процессора
         if (TimerGpu.Enabled == true) 
         {
          TimerGpu.Enabled = false;
          TimerGpu.Stop();
          ButtonVideoCard.Enabled = true;

          TimerCpu.Enabled = true;
          TimerCpu.Start();
          ButtonProcessor.Enabled = false;
            
         }
          TimerCpu.Enabled = true;
          TimerCpu.Start();
          ButtonProcessor.Enabled = false;
        }

        /// <summary>
        /// Кнопка обновления видеокарты
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonVideoCard_Click(object sender, EventArgs e)
        {
         //провенряем на наличие текста и делаем по умолчанию невидимым
         if (StatusWork.Text != "" && StatusWork.Visible == true)
         {
          StatusWork.Text = "";
          StatusWork.Visible = false;
          ProgressLoad.Value = 0;
          ProgressLoad.Visible = false;
         }


         if (TimerCpu.Enabled == true)
         {
            //выключаем таймер процессора и разблокируем кнопку
            TimerCpu.Enabled = false;
            TimerCpu.Stop();
            ButtonProcessor.Enabled = true;

            //запускаем таймер загрузки видеокарты и блокируем кнопку на время выполнения
            TimerGpu.Enabled = true;
            TimerGpu.Start();
            ButtonVideoCard.Enabled = false;
         }
         else if (TimerCpu.Enabled == false) 
         {
          TimerGpu.Enabled = true;
          TimerGpu.Start();
          ButtonProcessor.Enabled = false;
         }
        }

        /// <summary>
        /// Алгоритм мониторинга видеокарты
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void TimerGpu_Tick(object sender, EventArgs e)
        {
          //выключаем таймер
          TimerGpu.Enabled = false;
          TimerGpu.Stop();
          //вызываем метод мониторинга видеокарты
          AddGpu();
          //запускаем таймер
          TimerGpu.Enabled = true;
          TimerGpu.Start();
        }

        /// <summary>
        /// Кнопка закрытия программы
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonExitProgramm_Click(object sender, EventArgs e)
        {
          //выключаем все таймеры и выключаем программу
          CloseMethod();
        }

        private void StatusWork_Click(object sender, EventArgs e)
        {

        }
    }
}
