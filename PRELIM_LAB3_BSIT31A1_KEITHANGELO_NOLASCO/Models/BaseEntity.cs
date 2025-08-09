using System;

namespace PRELIM_LAB3_BSIT31A1_KEITHANGELO_NOLASCO.Models
{
    public abstract class BaseEntity : IDescribeable
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; } 
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }

        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - BirthDay.Year;
            if (BirthDay.Date > today.AddYears(-age)) age--;
            return age;
        }

        public string GetFullName()
        {
            if (!string.IsNullOrWhiteSpace(MiddleName))
                return $"{FirstName} {MiddleName[0]}. {LastName}";
            return $"{FirstName} {LastName}";
        }

        public virtual string GetDescription()
        {
            return $"{GetFullName()} {GetAge()}";
        }
    }
}
