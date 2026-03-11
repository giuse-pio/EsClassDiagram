using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace EsClassDiagram
{
    public class DonateFor
    {
        public List<Azienda> Aziende { get; set; } = new();
        public List<Donatore> Donatori { get; set; } = new();

        public List<Donazione> Donazioni { get; set; } = new();

        public double TotaleDonazioni(Progetto progetto)
        {
            double totale = 0;
            foreach (var donazione in Donazioni)
            {
                if(donazione.Progetto == progetto)
                {
                    totale += donazione.Importo;
                }
            }
            return totale;
        }

        public List<Progetto> RaggiungimentoFinanziamentiRichiesti()
        {
            List<Progetto> progettiCheHannoRaggiuntoIFinanziamenti = new();
            foreach (var azienda in Aziende)
            {
                foreach (var progetto in azienda.Progetti)
                {
                    if(progetto.FinanziamentoRichiesto == TotaleDonazioni(progetto))
                    {
                        progettiCheHannoRaggiuntoIFinanziamenti.Add(progetto);
                    }
                }
            }
            return progettiCheHannoRaggiuntoIFinanziamenti;
        }
        public double MediaDonazioni(List<Donazione> donazioni)
        {
           double somma = 0;
            double media = 0;
            foreach (var donazione in donazioni)
            {
                somma += donazione.Importo;
            }
            if (donazioni.Count > 0)
            {
                media = somma / donazioni.Count;
            }
            return media;
        }

        public double TotaleImportoFinanziamentiOttenuti(Azienda azienda)
        {
            double TotaleFinanziamenti = 0;
            foreach (var progetto in azienda.Progetti)
            {
                TotaleFinanziamenti += TotaleDonazioni(progetto);
            }
            return TotaleFinanziamenti;
        }

        public Progetto ProgettoConPiuDonazioni()
        {
            int donazioniMassime = 0;
            Progetto progettoConPiuDonazioni = null;
            foreach(var azienda in Aziende)
            {
                foreach(var progetto in azienda.Progetti)
                {
                    int numeroDonazioni = 0;
                    foreach(var donazione in Donazioni)
                    {
                        if(donazione.Progetto == progetto)
                        {
                            numeroDonazioni++;
                        }
                    }
                    if(numeroDonazioni > donazioniMassime)
                    {
                        donazioniMassime = numeroDonazioni;
                        progettoConPiuDonazioni = progetto;
                    }
                }
            }
            return progettoConPiuDonazioni;
        }
    }
}