using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContactsBusinessLayer;

namespace ContactsConsoleApp
{
    internal class Program
    {
        public static void testFindContact(int ID)
        {
            clsContact contact = clsContact.Find(ID);

            if (contact != null) {

                Console.WriteLine(contact.FirstName + " " + contact.LastName);
                Console.WriteLine(contact.Email);
                Console.WriteLine(contact.Phone);
                Console.WriteLine(contact.Address);
                Console.WriteLine(contact.DateOfBirth);
                Console.WriteLine(contact.CountryID);
                Console.WriteLine(contact.ImagePath);
            }

            else
            {
                Console.WriteLine("Contact Not Found");
            }
        }

        public static void testAddNewContact()
        {
            clsContact Contact = new clsContact();

            Contact.FirstName = "Fadi";
            Contact.LastName = "Maher";
            Contact.Email = "A@a.com";
            Contact.Phone = "010010";
            Contact.Address = "address1";
            Contact.DateOfBirth = new DateTime(1977, 11, 6, 10, 30, 0);
            Contact.CountryID = 1;
            Contact.ImagePath = "";

            if (Contact.Save()) {

                Console.WriteLine("Contact Added Succsessfully! With ID = "
                    + Contact.ContactID);
            }
            else
            {
                Console.WriteLine("Failed to Save Contact");
            }
        }

        public static void testUpdateContact(int ID) {

            clsContact Contact = clsContact.Find(ID);

            Contact.FirstName = "Lina";
            Contact.LastName = "Maher";
            Contact.Email = "A@a.com";
            Contact.Phone = "010010";
            Contact.Address = "address1";
            Contact.DateOfBirth = new DateTime(1977, 11, 6, 10, 30, 0);
            Contact.CountryID = 1;
            Contact.ImagePath = "";

            if (Contact.Save())
            {

                Console.WriteLine("Contact Updated Succsessfully! ");
            }
            else
            {
                Console.WriteLine("Failed to Update Contact");
            }

        }

        public static void testDeleteContact(int ID) {

            if (clsContact.IsContactExist(ID))
            {

                if (clsContact.Delete(ID))
                {
                    Console.WriteLine("Contact Deleted Succsessfully");
                }
                else
                {
                    Console.WriteLine("Failed To Delete Contact");
                }
            }
            else
            {
                Console.WriteLine("Cannot Delete, Contact Is Not Found");
            }

           
        }

        public static void ListContacts()
        {
            DataTable DataTable = clsContact.GetAllContacts();

            Console.WriteLine("Contact Data : ");

            foreach (DataRow row in DataTable.Rows) {
                Console.WriteLine($"{row["ContactID"]},  {row["FirstName"]} {row["LastName"]}");
            }
        }

        public static void testIsContactExist(int ID)
        {

            if (clsContact.IsContactExist(ID)) {

                Console.WriteLine("Yes, Contact Is There.");
            }
            else
            {
                Console.WriteLine("No, Contact Is Not There");
            }
        }

        public static void testFindCountryByID(int ID)
        {
            clsCountry Country = clsCountry.Find(ID);

            if (Country != null) {

                Console.WriteLine("Country Found: ");
                Console.WriteLine("Country ID : " + Country.CountryID);
                Console.WriteLine("Country Name : " + Country.CountryName);
                Console.WriteLine("Country Code : " + Country.Code);
                Console.WriteLine("Country Phone Code : " + Country.PhoneCode);
            }
            else
            {
                Console.WriteLine("Country Not Found");
            }
        }

        public static void testFindCountryByName(string CountryName) {

            clsCountry Country = clsCountry.Find(CountryName);

            if (Country != null) {

                Console.WriteLine("Country Found: ");
                Console.WriteLine("Country ID : " + Country.CountryID);
                Console.WriteLine("Country Name : " + Country.CountryName);
                Console.WriteLine("Country Code : " + Country.Code);
                Console.WriteLine("Country Phone Code : " + Country.PhoneCode);
            }
            else
            {
                Console.WriteLine("Country Not Found");
            }
        }

        public static void testIsCountryExist(string CountryName)
        {
            if (clsCountry.IsCountryExsist(CountryName))
            {
                Console.WriteLine("Yes, Country is There");
            }
            else
            {
                Console.WriteLine("No Country is Not There");
            }
        }

        public static void testAddNewCountry()
        {
            clsCountry Country = new clsCountry();
            Country.CountryName = "Jordan";
            Country.Code = "JOR";
            Country.PhoneCode = "962";

            if (Country.Save())
                Console.WriteLine("Country Added Succssefully With ID : " + Country.CountryID);
            else
                Console.WriteLine("Failed To Add Country");

        }

        public static void ListCountries()
        {
            DataTable CountriesTable = clsCountry.GetAllCountries();

            foreach (DataRow Row in CountriesTable.Rows) {

                Console.WriteLine($"{Row["CountryID"]} , " +
                    $"{Row["CountryName"]}, {Row["Code"]}, {Row["PhoneCode"]}");


            }
        }

        public static void testUpdateCountry(int ID)
        {
            clsCountry country = clsCountry.Find(ID);

            country.CountryName = "Jo";
            country.Code = "";
            country.PhoneCode = "";

            if (country.Save()) {

                Console.WriteLine("Country Updated Sucssesfully");
            }
            else
            {
                Console.WriteLine("Failed To Update Country");
            }
        }

        public static void testDeleteCountry(int ID)
        {
            if (clsCountry.IsCountryExsist(ID))
            {
                if (clsCountry.Delete(ID))
                {
                    Console.WriteLine("Country Deleted Succsessfully");
                }
                else
                    Console.WriteLine("Cannot Delete Country");
            }
            else
            {
                Console.WriteLine("Cannot Delete Country Is Not Found");
            }

        }
        static void Main(string[] args)
        {
            // testFindContact(15);
            //testAddNewContact();
            //testUpdateContact(1);

            //testDeleteContact(100);

            //ListContacts();

            //testIsContactExist(100);

            //testFindCountryByID(1);

            //testFindCountryByName("Canada");

            //testIsCountryExist("canada");

            //testAddNewCountry();

            //testUpdateCountry(7);

            //ListCountries();

            testDeleteCountry(6);
        }
    }
}
