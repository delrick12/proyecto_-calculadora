using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;


namespace proyecto__calculadora
{
    public class Cls_operacion
    {
        private static double numero1;
        private static double numero2;

        public static Boolean suma = false;
        public static Boolean resta = false;
        public static Boolean rcuadrada = false;
        public static Boolean multiplicacion = false;
        public static Boolean division = false;
        public static Boolean factorizar = false;
        public static Boolean expo = false;
        public static Boolean cubi = false;
        public static Boolean fibo = false;


        public Cls_operacion()
        {
            numero1 = 0;
            numero2 = 0;

        }

        public static double Numero1
        {
            get { return numero1; }
            set { numero1 = value; }
        }

        public static double Numero2
        {
            get { return numero2; }
            set { numero2 = value; }
        }

        public static double sumar()
        {
            return (numero1 + numero2); //usamos las minusculas porque a pesar de ser privadas estan en la misma clase
        }
        public static double restar()
        {
            return (numero1 - numero2);
        }
        public static double multiplicar()
        {
            return (numero1 * numero2);
        }
        public static double dividir()
        {
            return (numero1 / numero2);
        }
        public static double raizcuadrada()
        {
            return Math.Sqrt(numero1);

        }
        public static double factorial()
        {
            double fact = 1;
            for (int i = 1; i <= numero1; i++) {
                fact = fact * i;
            }
            return fact;
        }
        public static double cuadrado()
        {
            return Math.Pow(numero1, 2);
        }
        public static double cubica()
        {
            return Math.Pow(numero1, 3);
        }
        public static double fibonacci()
        {
            double a = 0;
            double b = 1;
            double temp;
            for (int i = 0; i < numero1; i++)
            {
                temp = a;
                a = b;
                b = temp + b;
            }
            return a;
        }

    }
}