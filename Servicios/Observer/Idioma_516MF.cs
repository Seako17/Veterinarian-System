using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicios_516MF.Observer
{
    public static class Idioma_516MF
    {
        private static List<IObserverIdioma_516MF> _observers = new List<IObserverIdioma_516MF> ();

        public static void Attach_516MF(IObserverIdioma_516MF observer)
        {
            if(!_observers.Contains(observer)) { _observers.Add(observer); }
        }

        public static void Detach_516MF(IObserverIdioma_516MF observer)
        {
            if (_observers.Contains(observer)) { _observers.Remove(observer); }
        }

        public static void Notify_516MF()
        {
            foreach(var ob in _observers)
            {
                ob.UpdateIdioma_516MF();
            }
        }
    }
}