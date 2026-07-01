using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Proiect_PIU
{
    public class Medicamente
    {
        //declarare variabile
        public string nume { get; set; }
        public string expirare ;
        public int nrcapsule;

        //constructor implicit
        public Medicamente()
        {
            nume = string.Empty;
            expirare = string.Empty;
            nrcapsule = 0;
        }
        //constructor care implementeaza sirul de caractere 
        public Medicamente(string medicam)
        {
            string[] info = medicam.Split(',');
            nume = info[0];
            expirare = info[1];
            nrcapsule = Convert.ToInt32(info[2]);
        }
        //conversie la sir
        public string ConversieLaSir()
        {
            return $"\nMedicament: {nume}\nData expirare {expirare}\nNumar capusle {nrcapsule}";
        }
        //conversie la sir pentru fisiere
        public string ConversieSirFisier()
        {
            return $"{nume},{expirare},{nrcapsule}";
        }

        
    }

}
