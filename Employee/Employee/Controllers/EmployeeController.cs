using Employee.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Employee.Controllers
{
    public class EmployeeController : Controller
    {
        string connection = @"Data Source=KARTHIK\SQLEXPRESS;Initial Catalog=Emp_Dasbboard;Integrated Security=SSPI;";


        // GET: Employee
        public ActionResult Index()
        {

            List<EmployeeModel> employees = new List<EmployeeModel>();

            //EmployeeModel employeeModel = null;


            SqlConnection sqlconn = new SqlConnection();
            sqlconn.ConnectionString = connection;

            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.CommandText = "ListEmployee";
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.Connection = sqlconn;

           
            sqlconn.Open();

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            if (sqlDataReader.HasRows)
            {
                while (sqlDataReader.Read())
                {
                    EmployeeModel employeeModel = new EmployeeModel(); // create a new object every time

                    employeeModel.EmpID = Convert.ToInt32(sqlDataReader["EmpID"]);
                    employeeModel.EmpName = sqlDataReader["EmpName"].ToString();
                    employeeModel.ContactNo = sqlDataReader["ContactNo"].ToString();
                    employeeModel.Address = sqlDataReader["Address"].ToString();
                    employeeModel.City = sqlDataReader["City"].ToString();
                    employeeModel.JoiningDate = Convert.ToDateTime(sqlDataReader["JoiningDate"]);
                    employeeModel.ProjectName = sqlDataReader["ProjectName"].ToString();
                    employeeModel.RoleName = sqlDataReader["RoleName"].ToString();
                    employeeModel.DepartmentName = sqlDataReader["DepartmentName"].ToString();

                    employees.Add(employeeModel);
                }
            }


            sqlconn.Close();
            
            return View(employees);
        }

        // GET: Employee/Details/5
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Use id.Value safely here now
            var employee = GetEmployeeDetail(id.Value);
            if (employee == null)
            {
                return HttpNotFound();
            }

            return View(employee);
        }


        // GET: Employee/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        public ActionResult Create(EmployeeModel employeeModel)
        {
            try
            {
                // TODO: Add insert logic here
                SqlConnection sqlconn = new SqlConnection();
                sqlconn.ConnectionString = connection;

                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandText = "EmployeeInsert";
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                sqlCommand.Connection = sqlconn;


                sqlCommand.Parameters.AddWithValue("@EmpName", employeeModel.EmpName);
                sqlCommand.Parameters.AddWithValue("@ContactNo", employeeModel.ContactNo);
                sqlCommand.Parameters.AddWithValue("@Address", employeeModel.Address);
                sqlCommand.Parameters.AddWithValue("@City", employeeModel.City);
                sqlCommand.Parameters.AddWithValue("@JoiningDate", employeeModel.JoiningDate);
                sqlCommand.Parameters.AddWithValue("@ProjectName", employeeModel.ProjectName);
                sqlCommand.Parameters.AddWithValue("@RoleName", employeeModel.RoleName);
                sqlCommand.Parameters.AddWithValue("@DepartmentName", employeeModel.DepartmentName);

                sqlconn.Open();
                sqlCommand.ExecuteNonQuery();

                sqlconn.Close();

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Employee/Edit/5
        public ActionResult Edit(int id)
        {
            EmployeeModel empModel = GetEmployeeDetail(id);

            if(empModel == null)
            {
                Console.WriteLine("Emp ID is not found or empty");
                return HttpNotFound();
            }

            return View(empModel);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, EmployeeModel employeeModel)
        {
            try
            {
                // TODO: Add update logic here
                SqlConnection sqlconn = new SqlConnection();
                sqlconn.ConnectionString = connection;

                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandText = "EmployeeUpdate";
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                sqlCommand.Connection = sqlconn;

                sqlCommand.Parameters.AddWithValue("@EmpID", id);
                sqlCommand.Parameters.AddWithValue("@EmpName", employeeModel.EmpName);
                sqlCommand.Parameters.AddWithValue("@ContactNo", employeeModel.ContactNo);
                sqlCommand.Parameters.AddWithValue("@Address", employeeModel.Address);
                sqlCommand.Parameters.AddWithValue("@City", employeeModel.City);
                sqlCommand.Parameters.AddWithValue("@JoiningDate", employeeModel.JoiningDate);
                sqlCommand.Parameters.AddWithValue("@ProjectName", employeeModel.ProjectName);
                sqlCommand.Parameters.AddWithValue("@RoleName", employeeModel.RoleName);
                sqlCommand.Parameters.AddWithValue("@DepartmentName", employeeModel.DepartmentName);

                sqlconn.Open();
                sqlCommand.ExecuteNonQuery();

                sqlconn.Close();

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Employee/Delete/5
        public ActionResult Delete(int id)
        {
            EmployeeModel empModel = GetEmployeeDetail(id);

            return View(empModel);
        }

        // POST: Employee/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, EmployeeModel employeeModel)
        {
            try
            {
                // TODO: Add delete logic here
                SqlConnection sqlconn = new SqlConnection();
                sqlconn.ConnectionString = connection;

                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandText = "EmployeeDelete";
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                sqlCommand.Connection = sqlconn;

                sqlCommand.Parameters.AddWithValue("@EmpID", id);

                sqlconn.Open();
                sqlCommand.ExecuteNonQuery();

                sqlconn.Close();


                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }


        private EmployeeModel GetEmployeeDetail(int id)
        {
            EmployeeModel employeeModel = new EmployeeModel();

            try
            {

                SqlConnection sqlconn = new SqlConnection();
                sqlconn.ConnectionString = connection;

                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.CommandText = "EmployeeDetail";
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
                sqlCommand.Connection = sqlconn;

                sqlCommand.Parameters.AddWithValue("@EmpID", id);

                sqlconn.Open();

                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

                if (sqlDataReader.HasRows)
                {
                    while (sqlDataReader.Read())
                    {

                        employeeModel.EmpID = Convert.ToInt32(sqlDataReader["EmpID"]);
                        employeeModel.EmpName = sqlDataReader["EmpName"].ToString();
                        employeeModel.ContactNo = sqlDataReader["ContactNo"].ToString();
                        employeeModel.Address = sqlDataReader["Address"].ToString();
                        employeeModel.City = sqlDataReader["City"].ToString();
                        employeeModel.JoiningDate = Convert.ToDateTime(sqlDataReader["JoiningDate"]);
                        employeeModel.ProjectName = sqlDataReader["ProjectName"].ToString();
                        employeeModel.RoleName = sqlDataReader["RoleName"].ToString();
                        employeeModel.DepartmentName = sqlDataReader["DepartmentName"].ToString();
                    }
                    return employeeModel;


                }
            }
            catch
            {

            }
            return employeeModel;


        }
    }
}
