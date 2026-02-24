using BE_516MF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BLL_516MF
{
    public class BLLSerialize_516MF
    {
        public BLLSerialize_516MF() { }
        public void Serializar_516MF(List<Proveedor_516MF> proveedores, string ruta)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Proveedor_516MF>));

                using (FileStream fs = new FileStream(ruta, FileMode.Create))
                {
                    serializer.Serialize(fs, proveedores);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al serializar: " + ex.Message);
            }
        }

        public List<Proveedor_516MF> Deserializar_516MF(string ruta)
        {
            using (FileStream fs = new FileStream(ruta, FileMode.Open))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Proveedor_516MF>));
                return (List<Proveedor_516MF>)serializer.Deserialize(fs);
            }
        }
    }
}