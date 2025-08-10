using Microsoft.AspNetCore.Mvc;
using Sample_Retrieve.Models;
using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Web;
using System.Data;
using System;


namespace Sample_Retrieve.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection myConnection = new SqlConnection(Globals.ConnectionString);


        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Insert()
        {
            return View();
        }

        public ActionResult Update()
        {
            return View();
        }

        public ActionResult Delete()
        {
            return View();
        }

        public ActionResult Doinsert(string fullName, string clubName, int age, decimal membershipFee)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO ClubMembership (FullName, ClubName, Age, MembershipFee) VALUES('"+fullName+"', '"+clubName+"', age, membershipFee)", myConnection);

                //// Add parameters to prevent SQL injection
                //cmd.Parameters.AddWithValue("@fullName", fullName);
                //cmd.Parameters.AddWithValue("@clubName", clubName);
                //cmd.Parameters.AddWithValue("@age", age);
                //cmd.Parameters.AddWithValue("@membershipFee", membershipFee);

                myConnection.Open();
                ViewBag.Message = "Success: " + cmd.ExecuteNonQuery() + " Row(s) added";
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult DoUpdate(int id, string FullName)
        {
            try
            {
                //SqlCommand cmd = new SqlCommand("UPDATE ClubMembership SET FullName=@name WHERE ID=@id", myConnection);

                SqlCommand cmd = new SqlCommand("Update ClubMembership  SET FullName='" + FullName + "' where ID=" + id, myConnection);
                //cmd.Parameters.AddWithValue("@id", id);
                //cmd.Parameters.AddWithValue("@name", name);

                myConnection.Open();
                ViewBag.Message = "Success: " + cmd.ExecuteNonQuery() + " Row(s) updated";
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult DoDelete(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM ClubMembership WHERE ID=@id", myConnection);
                cmd.Parameters.AddWithValue("@id", id);

                myConnection.Open();
                ViewBag.Message = "Success: " + cmd.ExecuteNonQuery() + " Row(s) deleted";
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }
    

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}