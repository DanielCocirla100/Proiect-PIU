using System.Collections;

namespace Proiect_PIU
{
    //creare interfata
    public interface IStocareData
    {
        void Add(Medicamente m);
        public ArrayList GetMedicamente();
    }
}