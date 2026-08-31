using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Labirintus_Jatek
{
    public class JatekVezerlo
    {
        private LabirintusModel _model;
        private KonzolraVizualizalas _vizualizacio;
        public JatekVezerlo(LabirintusModel model, KonzolraVizualizalas vizualizacio)
        {
            _model = model;
            _vizualizacio = vizualizacio;

            vizualizacio.KonzolraKiiras(model);

            while (model.JatekFut == true)
            {
                model.MozgasFolyamatok();
                vizualizacio.KonzolraKiiras(model);
            }

            if (model.Nyert == true)
            {
                Console.WriteLine("\nKijutottál! Nyertél!");
            }
            else
            {
                Console.WriteLine("\nKiléptél.");
            }

        }


    }
}