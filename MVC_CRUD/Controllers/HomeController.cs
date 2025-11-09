using MVC_CRUD.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CRUD.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {

            List<Item> items = new List<Item>();

            var conStr = ConfigurationManager.ConnectionStrings["mvc_crud"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                var query = "select * from Items";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader data = cmd.ExecuteReader();


                while (data.Read())
                {
                    Item item = new Item();

                    item.Id = Convert.ToInt32(data["Id"]);

                    item.Name = data["Name"].ToString();
                    item.Price = (decimal)Convert.ToDouble(data["Price"]);

                    items.Add(item);

                }

            }


            return View(items);
        }

        public ActionResult AddItem()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddItem(string Name, string Price)
        {
            var conStr = ConfigurationManager.ConnectionStrings["mvc_crud"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                var query = "insert into Items (Name, Price) values (@name, @price)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", Name);
                decimal price = Convert.ToDecimal(Price);
                cmd.Parameters.AddWithValue("@price", price);

                


                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("AddItem");



            }


        }

        [HttpGet]
        public ActionResult update(int Id)
        {
            Item item = new Item();
            var conStr = ConfigurationManager.ConnectionStrings["mvc_crud"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                var query = "select * from Items where Id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", Id);
                con.Open();
                SqlDataReader data = cmd.ExecuteReader();

                while (data.Read())
                {
                    item.Id = Convert.ToInt32(data["Id"]);
                    item.Name = data["Name"].ToString();
                    item.Price = (decimal)Convert.ToDouble(data["Price"]);
                }


            }
                return View(item);
        }

        [HttpPost]
        public ActionResult update(string Id, string Name, string Price)
        {
            var conStr = ConfigurationManager.ConnectionStrings["mvc_crud"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                var query = "update Items  set Name = @name, Price = @price where Id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", Name);
                decimal price = Convert.ToDecimal(Price);
                cmd.Parameters.AddWithValue("@price", price);
                decimal id = Convert.ToInt32(Id);
                cmd.Parameters.AddWithValue("@id", id);




                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("AddItem");



            }
        }
      
    }
}