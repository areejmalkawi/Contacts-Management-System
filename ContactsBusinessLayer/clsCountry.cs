using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ContactsDataAccessLayer;

namespace ContactsBusinessLayer
{
    public class clsCountry
    {
        enum enMode {AddNew = 0, Update = 1}

        enMode Mode = enMode.AddNew;
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public string Code { get; set; }

        public string PhoneCode { get; set; }


        bool _AddNewCountry()
        {
            this.CountryID = clsCountriesDataAccess.AddNewCountry(this.CountryName
                , this.Code, this.PhoneCode);
            return (CountryID != -1);
        }

        bool _UpdateCountry()
        {
            return clsCountriesDataAccess.UpdateCountry(this.CountryID, this.CountryName,
                this.Code, this.PhoneCode);
        }
        public clsCountry()
        {

            this.CountryID = 1;
            this.CountryName = "";
            this.Code = "";
            this.PhoneCode = "";

            Mode = enMode.AddNew;
        }

        private clsCountry(int CountryID, string CountryName, string Code, string PhoneCode)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
            this.Code = Code;
            this.PhoneCode = PhoneCode;

            Mode = enMode.Update;
        }

        public static clsCountry Find(int CountryID)
        {
            string CountryName = "";
            string Code = "";
            string PhoneCode = "";

            if (clsCountriesDataAccess.FindCountryByID(CountryID, ref CountryName, 
                ref Code, ref PhoneCode))
                return new clsCountry(CountryID, CountryName, Code, PhoneCode);
            else
                return null;
        }

        public static clsCountry Find(string CountryName)
        {
            int CountryID = -1;
            string Code = "";
            string PhoneCode = "";

            if (clsCountriesDataAccess.FindCountryByName(CountryName, ref CountryID,
                ref Code, ref PhoneCode))
            {
                return new clsCountry(CountryID, CountryName, Code, PhoneCode);
            }
            else
            {
                return null;
            }
        }

        public bool Save()
        {
            switch (Mode) {
                case enMode.AddNew:
                    if (_AddNewCountry())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateCountry();
            }

            return false;
        }

        public static bool Delete(int ID)
        {
            return clsCountriesDataAccess.DeleteCountry(ID);
        }

        public static DataTable GetAllCountries()
        {
            return clsCountriesDataAccess.GetAllCountries();
        }

        public static bool IsCountryExsist(string CountryName)
        {

            return clsCountriesDataAccess.IsCountryExists(CountryName);
        }

        public static bool IsCountryExsist(int CountryID)
        {
            return clsCountriesDataAccess.IsCountryExists(CountryID);
        }
    }
}
