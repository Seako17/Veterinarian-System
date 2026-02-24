using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Servicios_516MF.Observer
{
    public static class GestionIdioma_516MF
    {
        private static Dictionary<string, object> _traducciones_516MF = new Dictionary<string, object>();
        public static string _idioma;

        public static void CargaLenguaje_516MF(string idioma)
        {
            string archivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ArchivosIdiomas", $"{idioma}.json");

            _idioma = idioma;

            if (File.Exists(archivo))
            {
                string json = File.ReadAllText(archivo);
                _traducciones_516MF = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                Idioma_516MF.Notify_516MF();
            }
            else
            {
                throw new Exception(GestionIdioma_516MF.Get_516MF("errores.ArchivoNoEncontrado"));
            }
        }

        public static string Get_516MF(string clave)
        {
            var claves = clave.Split('.');
            object current = _traducciones_516MF;
            foreach (var subclave in claves)
            {
                if (subclave.Contains('['))
                {
                    var name = subclave.Substring(0, subclave.IndexOf('['));
                    var indexStr = subclave.Substring(subclave.IndexOf('[') + 1);
                    indexStr = indexStr.TrimEnd(']');
                    int index = int.Parse(indexStr);

                    if (current is Dictionary<string, object> dict && dict.ContainsKey(name))
                    {
                        if (dict[name] is JsonElement element && element.ValueKind == JsonValueKind.Array)
                        {
                            var item = element[index];
                            return item.ToString();
                        }
                    }
                }
                else
                {
                    if (current is Dictionary<string, object> dict && dict.ContainsKey(subclave))
                    {
                        current = dict[subclave];
                        if (current is JsonElement el)
                        {
                            if (el.ValueKind == JsonValueKind.Object)
                            {
                                current = JsonSerializer.Deserialize<Dictionary<string, object>>(el.GetRawText());
                            }
                            else
                            {
                                return el.ToString();
                            }
                        }
                    }
                    else
                    {
                        return clave;
                    }
                }
            }
            return current?.ToString() ?? clave;
        }
    }
}