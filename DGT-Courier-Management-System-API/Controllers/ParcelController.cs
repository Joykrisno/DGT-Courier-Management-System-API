using DGT_Courier_Management_System_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace DGT_Courier_Management_System_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParcelController : ControllerBase
    {
        private readonly DatabaseHelper _dbHelper;

        public ParcelController(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        [HttpPost("add")]
        public IActionResult AddParcel(Parcel parcel)
        {
            using (var connection = _dbHelper.GetConnection())
            {
                connection.Open();
                var query = "INSERT INTO Parcels (SenderName, ReceiverName, ReceiverAddress, Status, CourierStaffId, CreatedAt, DeliveredAt) VALUES (@SenderName, @ReceiverName, @ReceiverAddress, @Status, @CourierStaffId, @CreatedAt, @DeliveredAt)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SenderName", parcel.SenderName);
                    command.Parameters.AddWithValue("@ReceiverName", parcel.ReceiverName);
                    command.Parameters.AddWithValue("@ReceiverAddress", parcel.ReceiverAddress);
                    command.Parameters.AddWithValue("@Status", parcel.Status);
                    command.Parameters.AddWithValue("@CourierStaffId", parcel.CourierStaffId);
                    command.Parameters.AddWithValue("@CreatedAt", parcel.CreatedAt);
                    command.Parameters.AddWithValue("@DeliveredAt", (object)parcel.DeliveredAt ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }

            return Ok("Parcel Added Successfully");
        }


        [HttpGet("{id}")]
        public IActionResult GetParcel(int id)
        {
            using (var connection = _dbHelper.GetConnection())
            {
                connection.Open();
                var query = "SELECT * FROM Parcels WHERE ParcelId = @ParcelId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ParcelId", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var parcel = new Parcel
                            {
                                ParcelId = (int)reader["ParcelId"],
                                SenderName = reader["SenderName"].ToString(),
                                ReceiverName = reader["ReceiverName"].ToString(),
                                Status = reader["Status"].ToString(),
                                CourierStaffId = (int)reader["CourierStaffId"]
                            };

                            return Ok(parcel);
                        }
                        else
                        {
                            return NotFound("Parcel Not Found");
                        }
                    }
                }
            }
        }
    }

}
