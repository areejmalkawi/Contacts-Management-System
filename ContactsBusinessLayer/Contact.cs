using ContactsDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ContactsBusinessLayer
{
    public class clsContact
    {
        public enum enMode { Update =  0, AddNew = 1}

        public enMode Mode = enMode.AddNew;
        public int ContactID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }

        public int CountryID { get; set; }

        public string ImagePath { get; set; }

        public clsContact()
        {
            this.ContactID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Email = "";
            this.Phone = "";
            this.Address = "";
            this.DateOfBirth = DateTime.Now;
            this.CountryID = -1;
            this.ImagePath = "";

            Mode = enMode.AddNew;
        }

        private clsContact(int contactID, string firstName, string lastName, string email,
            string phone, string address, DateTime dateOfBirth, int countryID,
            string imagePath)
        {
            this.ContactID = contactID;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
            this.Phone = phone;
            this.Address = address;
            this.DateOfBirth = dateOfBirth;
            this.CountryID = countryID;
            this.ImagePath = imagePath;

            Mode = enMode.Update;
        }

        public bool _AddNewContact()
        {
            this.ContactID = clsContactDataAccess.AddNewContact(this.FirstName, this.LastName,
                this.Email, this.Phone, this.Address, this.DateOfBirth, this.CountryID,
                this.ImagePath);

            return (ContactID != -1);
        }

        public bool _UpdateContact(int ID)
        {
            return clsContactDataAccess.UpadateContact(this.ContactID, this.FirstName, this.LastName,
            this.Email, this.Phone, this.Address, this.DateOfBirth,
            this.CountryID, this.ImagePath);
        }

        public static clsContact Find(int ID)
        {
            string FirstName = "", LastName = "", Email = "", Phone = "", Address = "",
                ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int CountryID = 1;

            if(clsContactDataAccess.GetContactInfoByID(ID, ref FirstName, ref LastName, 
                ref Email, ref Phone, ref Address, ref DateOfBirth, ref CountryID, 
                ref ImagePath))
            {
                return new clsContact(ID, FirstName, LastName, Email, Phone, Address, 
                    DateOfBirth, CountryID, ImagePath);
            }

            else
            {
                return null;
            }
        }


        public  bool Save()
        {
            switch (Mode)
            {
                case(enMode.AddNew):
                    if (_AddNewContact())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else 
                        return false;

                case (enMode.Update):
                    return _UpdateContact(this.ContactID);
            }

            return false;
        }

        public static bool Delete(int ID) { 
            return clsContactDataAccess.DeleteContact(ID);
        }

        public static DataTable GetAllContacts()
        {
            return clsContactDataAccess.GetAllContacts();
        }

        public static bool IsContactExist(int ID) { 
            return clsContactDataAccess.IsContactExist(ID);
        }
    }
}
