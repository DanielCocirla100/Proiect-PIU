using System;
using System.Collections.Generic;
using System.Text;

namespace Proiect_PIU
{
    public static class StocareFactory
    {
        //generare administrareStocare
        public static IStocareData administrareStocare()
        {
            return new AdministrareMedicamente("medicamente.txt");
        }
    }
}
