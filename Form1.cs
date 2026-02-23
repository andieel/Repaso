using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Repaso
{
    public partial class Form1 : Form
    {
        List<Empleado> empleados = new List<Empleado>();    
        public Form1()
        {
            InitializeComponent();
        }

        private void LeerEmpleado()
        {
            string fileName = @"Empleados.txt";

            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);

            
            while (reader.Peek() > -1)
            {
             
                //leer un empleado del archivo en cada vuelta del ciclo 
                Empleado empleado = new Empleado();

                empleado.NoEmpleado = Convert.ToInt16(reader.ReadLine());
                empleado.Nombre = reader.ReadLine();
                empleado.Apellido = reader.ReadLine(); 
                empleado.SueldoHora = Convert.ToDecimal (reader.ReadLine());

                //guardar empleado en la lista
                empleados.Add(empleado);
            }
            reader.Close();
        }

        private void GuardarEmpleado()
        {
            FileStream stream = new FileStream(@"Empleados.txt", FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer = new StreamWriter(stream);
            foreach (var empleado in empleados)
            {
                writer.WriteLine(empleado.NoEmpleado);
                writer.WriteLine(empleado.Nombre);
                writer.WriteLine(empleado.Apellido);
                writer.WriteLine(empleado.SueldoHora);
            }
            
            //writer.WriteLine(texto);
            writer.Close();
        }

        private void Mostrar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = empleados;
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonIngresar_Click(object sender, EventArgs e)
        {
            //clase, objeto
            Empleado empleado = new Empleado();
            empleado.NoEmpleado = Convert.ToInt16 (numericUpDownEmpleado.Value);
            empleado.Nombre = textBoxNombre.Text;   
            empleado.Apellido = textBoxApellido.Text;
            empleado.SueldoHora = numericUpDownSueldo.Value;

            //guardar la lista de "empleados" en el archivo
            empleados.Add(empleado);
            GuardarEmpleado();

            Mostrar(); 

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LeerEmpleado();
            Mostrar (); 
            x
        }
    }
}
