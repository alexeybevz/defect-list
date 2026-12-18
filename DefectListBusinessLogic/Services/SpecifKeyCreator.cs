using System;
using System.Collections.Generic;
using System.Linq;

namespace DefectListBusinessLogic.Services
{
    public class SpecifKeyCreator
    {
        const int LengthOfDetal = 50;

        public static string CreateKey(string descrOfDetal)
        {
            if (string.IsNullOrEmpty(descrOfDetal))
                throw new ArgumentException("При создании SpecifKey передана пустая строка");

            int descrMaxLength = (descrOfDetal.Length > LengthOfDetal) ? LengthOfDetal : descrOfDetal.Length;

            IEnumerable<char> charsIsLetterOrDigit =
                descrOfDetal.Substring(0, descrMaxLength)
                    .Where(char.IsLetterOrDigit)
                    .Select(char.ToUpper);

            return string.Concat(charsIsLetterOrDigit);
        }
    }
}