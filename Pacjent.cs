using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Walidacja
{
    public class Pacjent : IDataErrorInfo
    {
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public string Pesel { get; set; }
        public string Miasto { get; set; }
        public string Ulica { get; set; }
        public string NrDomu { get; set; }
        public string NrMieszkania { get; set; }
        public string KodPocztowy { get; set; }
        public string NumerTelefonu { get; set; }
        public string AdresEmail { get; set; }
        public string Error
        {
            get
            {
                throw new NotImplementedException();
            }
        }
        public string this[string wlasciwoscTowaru]
        {
            get
            {
                switch(wlasciwoscTowaru)
                {
                    case "Imie":
                        {
                            Regex regex = new Regex(@"^[^\s]*[A-Z]{1}[a-z]*$");
                            if (String.IsNullOrEmpty(Imie)) return "Pole \"imię\" nie może być puste.";
                            else if (!regex.IsMatch(Imie)) return "Niepoprawne imię (imię powinno zaczynać się wielką literą)";
                            break;
                        }
                    case "Nazwisko":
                        {
                            Regex regex = new Regex(@"^[^\s]*[A-Z]{1}[a-z]*$");
                            if (String.IsNullOrEmpty(Nazwisko)) return "Pole \"nazwisko\" nie może być puste.";
                            else if (!regex.IsMatch(Nazwisko)) return "Niepoprawne nazwisko (nazwisko powinno zaczynać się wielką literą).";
                            break;
                        }
                    case "Pesel":
                        {
                            Regex regex = new Regex(@"^[0-9]{11}$");
                            if (String.IsNullOrEmpty(Pesel)) return "Pole \"pesel\" nie może być puste.";
                            else if (!regex.IsMatch(Pesel)) return "Niepoprawny pesel (podaj 11-cyfrową liczbę).";
                            break;
                        }
                    case "Miasto":
                        {
                            Regex regex = new Regex(@"^[A-Z]{1}[a-zA-Z\s]*$");
                            if (String.IsNullOrEmpty(Miasto)) return "Pole \"miasto\" nie może być puste.";
                            else if (!regex.IsMatch(Miasto)) return "Niepoprawna nazwa miasta (nazwa miasta powinna zaczynać się wielką literą i zawierać same litery.)";
                            break;
                        }
                    case "Ulica":
                        {
                            Regex regex = new Regex(@"^[A-Z]{1}[a-zA-Z\s]*$");
                            if (String.IsNullOrEmpty(Ulica)) return "Pole \"ulica\" nie może być puste.";
                            else if (!regex.IsMatch(Ulica)) return "Niepoprawna ulica (nazwa ulicy powinna zaczynać się wielką literą i zawierać same litery.)";
                            break;
                        }
                    case "NrDomu":
                        {
                            Regex regex = new Regex(@"^[0-9]{1,4}$");
                            if (String.IsNullOrEmpty(NrDomu)) return "Pole \"numer domu\" nie może być puste.";
                            else if (!regex.IsMatch(NrDomu)) return "Niepoprawny numer domu (podaj liczbę maksymalnie 4-cyfrową).";
                            break;
                        }
                    case "NrMieszkania":
                        {
                            Regex regex = new Regex(@"^[0-9]{1,4}$");
                            if (String.IsNullOrEmpty(NrMieszkania)) return "Pole \"numer mieszkania\" nie może być puste.";
                            else if (!regex.IsMatch(NrMieszkania)) return "Niepoprawny numer mieszkania (podaj liczbę maksymalnie 4-cyfrową).";
                            break;
                        }
                    case "KodPocztowy":
                        {
                            Regex regex = new Regex(@"^[0-9]{2}[-]{1}[0-9]{3}$");
                            if (String.IsNullOrEmpty(KodPocztowy)) return "Pole \"kod pocztowy\" nie może być puste.";
                            else if (!regex.IsMatch(KodPocztowy)) return "Niepoprawny kod pocztowy (podaj cyfry według wzoru: ##-###).";
                            break;
                        }
                    case "NumerTelefonu":
                        {
                            Regex regex = new Regex(@"^[0-9]{9}$");
                            if (String.IsNullOrEmpty(NumerTelefonu)) return "Pole \"numer telefonu\" nie może być puste.";
                            else if (!regex.IsMatch(NumerTelefonu)) return "Niepoprawny numer telefonu (podaj liczby 9-cyfrową).";
                            break;
                        }
                    case "AdresEmail":
                        {
                            Regex regex = new Regex(@"^[^\s]*[\w]+[@]{1}[a-z]+[.]{1}[a-z]{2,3}$");
                            if (String.IsNullOrEmpty(AdresEmail)) return "Pole \"adres email\" nie może być puste.";
                            else if (!regex.IsMatch(AdresEmail)) return "Niepoprawny email (email powinien zawierać '@' oraz '.', po której powinny znajdować się 2 lub 3 cyfry.)";
                            break;
                        }
                }
                return "";
            }
        }
    }
}
