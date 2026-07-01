using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Proiect_PIU
{
    class AdministrareMedicamente:IStocareData
    {
        string NumeFisier;
        //creare constuctor
        public AdministrareMedicamente(String numFisier)
        {
            NumeFisier = numFisier;
            using(Stream deschide = File.Open(numFisier, FileMode.OpenOrCreate))
            {

            }
        }
        //adaugare medicament
        public void Add(Medicamente m)
        {
            using (StreamWriter scriere=new StreamWriter (NumeFisier, true))
            {
                scriere.WriteLine(m.ConversieSirFisier());
            }
        }
        //citire arraylist in fisier
        public ArrayList GetMedicamente()
        {
            ArrayList temp = new ArrayList();
            using (StreamReader citire =new StreamReader(NumeFisier))
            {
                string linie;
                while((linie=citire.ReadLine())!=null)
                {
                    Medicamente medicamFisier= new Medicamente(linie);
                    temp.Add(medicamFisier);
                }
            }
            return temp;
        }

        
        
    }
}
