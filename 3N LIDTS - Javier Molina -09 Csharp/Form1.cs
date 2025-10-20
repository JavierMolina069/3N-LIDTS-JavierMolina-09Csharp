using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace _3N_LIDTS___Javier_Molina__09_Csharp
{
    public partial class Form1 : Form
    {
        delegate void SetTextDelegate(string value);

        public SerialPort ArduinoPort
        {
            get;
        }
        public Form1()
        {
            InitializeComponent();
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM5";
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandLer);
            //ArduinoPort.Open();

            //vincular eventos

            this.btnConectar.Click += btnConectar_Click;
        }

        private void DataReceivedHandLer(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            //lb.Temp.Text = dato;
            Escribirtxt(dato);
        }

        private void Escribirtxt(string dato)
        {
            if (InvokeRequired)
                try
                {
                    Invoke(new SetTextDelegate(Escribirtxt), dato);
                }
                catch
                {
                    System.Console.WriteLine("Error al invocar");
                }
            else
            {
                lblTemperatura.Text = dato;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            btnDesconectar.Enabled = true;
            //btnConectar.Enabled = false;
            try
            {
                if (!ArduinoPort.IsOpen)
                {

                    ArduinoPort.Open();
                }
                if (int.TryParse(txtLimpTemp.Text, out int temperaturaLimit))
                {
                    string limitString = temperaturaLimit.ToString();
                    ArduinoPort.WriteLine(limitString);
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un número válido para el límite de temperatura.");
                }

                lblConexion.Text = "Conexión Ok";
                lblConexion.ForeColor = System.Drawing.Color.Green;
            }
            catch
            {
                MessageBox.Show("Así no se hace papi", "Error de Puerto de Comunicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;
            if (ArduinoPort.IsOpen)
                ArduinoPort.Close();
            lblConexion.Text = "Desconectado";
            lblConexion.ForeColor = System.Drawing.Color.Red;
            lblTemperatura.Text = "0";
        }
    }
}




                
