using System;
using System.ComponentModel.DataAnnotations;

namespace Lab0.Models
{
    public class EmployeeModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Imię jest wymagane")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Nazwisko jest wymagane")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "PESEL jest wymagany")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "PESEL musi zawierać dokładnie 11 cyfr")]
        public string PESEL { get; set; }

        [Required(ErrorMessage = "Stanowisko jest wymagane")]
        public string Position { get; set; }

        [Required(ErrorMessage = "Oddział jest wymagany")]
        public string Department { get; set; }

        [Display(Name = "Data zatrudnienia")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        [Display(Name = "Data zwolnienia")]
        [DataType(DataType.Date)]
        public DateTime? TerminationDate { get; set; }
    }
}