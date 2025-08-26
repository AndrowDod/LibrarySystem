using LibrarySystem.Data.Context;
using LibrarySystem.Services;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Helper
{
    internal class HelperFunctions
    {

        public static int ValidateInt(String output)
        {
            bool Flag = true;
            int intValue;
            do
            {
                Console.Write(Flag ? output : "inValid, Enter valid Number ") ;
                Flag =  int.TryParse(Console.ReadLine(), out intValue);
            }
            while (!Flag);
            return intValue;
        }

        public static String ValidateString(String output)
        {
            bool Flag = true;
            String StringValue;
            do
            {
                Console.Write(Flag ? output : "inValid, Enter valid String ");
                StringValue = Console.ReadLine();
                Flag = !StringValue.IsNullOrEmpty();
            }
            while (!Flag);
            return StringValue;
        }

        public static DateOnly ValidateDate(String output)
        {
            bool Flag = true;
            DateOnly dateValue;
            do
            {
                Console.Write(Flag ? output : "inValid, Enter valid Date ");
                Flag = DateOnly.TryParse(Console.ReadLine(), out dateValue);
            }
            while (!Flag);
            return dateValue;
        }

        public static decimal ValidateDecimal(String output)
        {
            bool Flag = true;
            decimal decimalValue;
            do
            {
                Console.Write(Flag ? output : "inValid, Enter valid Decimal :  ");
                Flag = decimal.TryParse(Console.ReadLine(), out decimalValue);
            }
            while (!Flag);
            return decimalValue;
        }



    }
}
