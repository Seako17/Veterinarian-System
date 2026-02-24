using DAL_516MF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_516MF
{
    public class BLLBackRestore_516MF
    {
        DALBackRestore_516MF _dal = new DALBackRestore_516MF();

        public void BackUpear_516MF(string directorio)
        {
            _dal.HacerBackUp_516MF(directorio);
        }

        public void Restorear_516MF(string ruta)
        {
            _dal.HacerRestore_516MF(ruta);
        }
    }
}