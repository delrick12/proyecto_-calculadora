using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace proyecto__calculadora
{
    public partial class WebForm1 : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
        protected void b0_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "0";
        }

        protected void b1_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "1";
        }

        protected void b2_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "2";
        }
        protected void b3_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "3";
        }
        protected void b4_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "4";
        }
        protected void b5_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "5";
        }
        protected void b6_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "6";
        }
        protected void b7_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "7";
        }
        protected void b8_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "8";
        }
        protected void b9_Click(object sender, EventArgs e)
        {
            lresultado.Text = lresultado.Text + "9";
        }

        protected void bclear_Click(object sender, EventArgs e)
        {
               lresultado.Text = string.Empty;
        }

        protected void bsuma_Click(object sender, EventArgs e)
        {
            Cls_operacion.suma = true;
            Cls_operacion.resta = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.division = false;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.cubi = false;
            Cls_operacion.expo = false;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToDouble(lresultado.Text);
            lresultado.Text = string.Empty;
        }

        protected void bresta_Click(object sender, EventArgs e)
        {
            Cls_operacion.resta = true;
            Cls_operacion.suma = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.division = false;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.cubi = false;
            Cls_operacion.expo = false;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToDouble(lresultado.Text);
            lresultado.Text = string.Empty;
        }
       
        protected void Bmulti_Click(object sender, EventArgs e)
        {
            Cls_operacion.multiplicacion = true;
            Cls_operacion.suma = false;
            Cls_operacion.resta = false;
            Cls_operacion.division = false;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.cubi = false;
            Cls_operacion.expo = false;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToDouble(lresultado.Text);
            lresultado.Text = string.Empty;
        }
        protected void Bdivi_Click(object sender, EventArgs e)
        {
            Cls_operacion.division = true;
            Cls_operacion.suma = false;
            Cls_operacion.resta = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.cubi = false;
            Cls_operacion.expo = false;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToDouble(lresultado.Text);
            lresultado.Text = string.Empty;
        }
        protected void Braiz_Click(object sender, EventArgs e)
        {
            Cls_operacion.rcuadrada = true;
            Cls_operacion.suma = false;
            Cls_operacion.resta = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.division = false;
            Cls_operacion.cubi = false;
            Cls_operacion.expo = false;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToInt32(lresultado.Text);
            lresultado.Text = Convert.ToString(Cls_operacion.raizcuadrada());
        }
        protected void Bcuadrado_Click(object sender, EventArgs e)
        {
            Cls_operacion.expo = true;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.suma = false;
            Cls_operacion.resta = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.division = false;
            Cls_operacion.cubi = false;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToInt32(lresultado.Text);
            lresultado.Text = Convert.ToString(Cls_operacion.cuadrado());
        }

        protected void Bcubica_Click(object sender, EventArgs e)
        {
            Cls_operacion.expo = false;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.suma = false;
            Cls_operacion.resta = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.division = false;
            Cls_operacion.cubi = true;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToInt32(lresultado.Text);
            lresultado.Text = Convert.ToString(Cls_operacion.cubica());
        }

        protected void bfactorial_Click(object sender, EventArgs e)
        {
            Cls_operacion.expo = false;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.suma = false;
            Cls_operacion.resta = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.division = false;
            Cls_operacion.cubi = false;
            Cls_operacion.factorizar = true;
            Cls_operacion.fibo = false;
            Cls_operacion.Numero1 = Convert.ToInt32(lresultado.Text);
            lresultado.Text = Convert.ToString(Cls_operacion.factorial());
        }
        protected void bfibo_Click(object sender, EventArgs e)
        {
            Cls_operacion.expo = false;
            Cls_operacion.rcuadrada = false;
            Cls_operacion.suma = false;
            Cls_operacion.resta = false;
            Cls_operacion.multiplicacion = false;
            Cls_operacion.division = false;
            Cls_operacion.cubi = false;
            Cls_operacion.factorizar = false;
            Cls_operacion.fibo = true;
            Cls_operacion.Numero1 = Convert.ToInt32(lresultado.Text);
            lresultado.Text = Convert.ToString(Cls_operacion.fibonacci());
        }


        protected void bigual_Click(object sender, EventArgs e)
        {
            Cls_operacion.Numero2 = Convert.ToDouble(lresultado.Text);
            if (Cls_operacion.suma == true)
            {
                lresultado.Text = Convert.ToString(Cls_operacion.sumar());
            }
            else if (Cls_operacion.resta == true)
            {
                lresultado.Text = Convert.ToString(Cls_operacion.restar());
            }
            else if (Cls_operacion.multiplicacion == true)
            {
                lresultado.Text = Convert.ToString(Cls_operacion.multiplicar());
            }
            else if (Cls_operacion.division == true)
            {
                lresultado.Text = Convert.ToString(Cls_operacion.dividir());
            }
            

        }

       
    }
}