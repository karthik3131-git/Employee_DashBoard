using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Employee.Models
{
    public class EmployeeModel
    {
        [Key] // Primary key
        public int EmpID { get; set; }

        [Required(ErrorMessage = "Employee Name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]

        public string EmpName { get; set; }

        [Required(ErrorMessage = "Contact Number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Contact number must be 10 digits")]

        public string ContactNo { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]

        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters")]

        public string City { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(50, ErrorMessage = "Department Name cannot exceed 50 characters")]
        public string DepartmentName { get; set; }

        [Required(ErrorMessage = "Role Name is required")]
        [StringLength(50, ErrorMessage = "Role Name cannot exceed 50 characters")]
        public string RoleName { get; set; }

        [Required(ErrorMessage = "Project Name is required")]
        [StringLength(50, ErrorMessage = "Project Name cannot exceed 50 characters")]
        public string ProjectName { get; set; }

        [Required(ErrorMessage = "Joining Date is required")]
        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }
    }
}