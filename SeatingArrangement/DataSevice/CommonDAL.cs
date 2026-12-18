using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using SeatingArrangement.Models;
using System.Web.Mvc;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

namespace SeatingArrangement.DataService
{
    public class CommonDAL
    {
        private readonly DBConnection SeatMgtSys;
        DBConnection conn = new DBConnection();
        DBConnection obj;
        public CommonDAL()
        {
            SeatMgtSys = new DBConnection();
            obj = new DBConnection();

        }

        public bool CheckISUserAvailable(string DomainId)
        {
            bool IsUser = false;
            try
            {
                string sp_name = "[GET_USER_INFO]";
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter {ParameterName = "@DomainId", SqlDbType = SqlDbType.VarChar,Value = DomainId }
                };

                string UserDomain = "";
                UserDomain = obj.ExecuteScalarString(sp_name, param);
                if (UserDomain == null || string.IsNullOrEmpty(UserDomain))
                {
                    IsUser = false;
                }
                else
                {
                    IsUser = true;
                }


                return IsUser;
            }
            catch (Exception ex)
            {
                // throw ex;
                return IsUser;
            }
        }

        public bool PostDepartmentDetail(DataTable dt)
        {
            // Create a list of SQL parameters
            List<SqlParameter> param = new List<SqlParameter>()
        {
            new SqlParameter
            {
                ParameterName = "@tbltask",
                SqlDbType = SqlDbType.Structured,
                Value = dt
            }
        };

            // Execute the stored procedure
            var result = SeatMgtSys.ExecuteReader("sp_InsertEmpSeatMgtData", param);

            // Check if the result indicates success
            return result != null; // Adjust based on what ExecuteReader returns
        }

        public List<SeatArrangementDetail> GetTheSeatArrangmentDetail()
        {
            List<SeatArrangementDetail> seatArrangementDetails = new List<SeatArrangementDetail>();

            // Use SeatMgtSys to get the database connection
            using (var connection = SeatMgtSys.GetConnection())
            {
                // Open the connection
                connection.Open();

                // Create a command to execute the stored procedure
                using (var command = new SqlCommand("sp_GetEmpSeatMgtData", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Execute the reader to fetch data
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Create a new instance of SeatArrangementDetail
                            var detail = new SeatArrangementDetail
                            {
                                Id = reader.GetInt64(reader.GetOrdinal("Id")),
                                EmpDomailId = reader.IsDBNull(reader.GetOrdinal("EmpDomailId")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpDomailId")),
                                EmployeeName = reader.IsDBNull(reader.GetOrdinal("EmployeeName")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmployeeName")),
                                BuildingName = reader.IsDBNull(reader.GetOrdinal("BuildingName")) ? string.Empty : reader.GetString(reader.GetOrdinal("BuildingName")),
                                FloorName = reader.IsDBNull(reader.GetOrdinal("FloorName")) ? string.Empty : reader.GetString(reader.GetOrdinal("FloorName")),
                                Wing = reader.IsDBNull(reader.GetOrdinal("Wing")) ? string.Empty : reader.GetString(reader.GetOrdinal("Wing")),
                                Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? string.Empty : reader.GetString(reader.GetOrdinal("Type")),
                                AllocatedNumberWS = reader.IsDBNull(reader.GetOrdinal("AllocatedNumberWS")) ? string.Empty : reader.GetString(reader.GetOrdinal("AllocatedNumberWS")),
                                Vacant = reader.IsDBNull(reader.GetOrdinal("Vacant")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vacant")),
                                Location = reader.IsDBNull(reader.GetOrdinal("Location")) ? string.Empty : reader.GetString(reader.GetOrdinal("Location")),
                                BusinessUnit = reader.IsDBNull(reader.GetOrdinal("BusinessUnit")) ? string.Empty : reader.GetString(reader.GetOrdinal("BusinessUnit")),
                                Department1 = reader.IsDBNull(reader.GetOrdinal("Department1")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department1")),
                                Department2 = reader.IsDBNull(reader.GetOrdinal("Department2")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department2")),
                                Department = reader.IsDBNull(reader.GetOrdinal("Department")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department")),
                                IsOccupied = reader.IsDBNull(reader.GetOrdinal("IsOccupied")) ? false : reader.GetBoolean(reader.GetOrdinal("IsOccupied")),
                                CreatedOn = reader.IsDBNull(reader.GetOrdinal("CreateddOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreateddOn"))
                            };


                            // Add the detail to the list
                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            return seatArrangementDetails;
        }
        public List<SeatArrangementDetail> GetBuildingMaster()
        {

            List<SeatArrangementDetail> buildingList = new List<SeatArrangementDetail>();
            var dt = conn.ExecuteReader("GetBuildings");

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SeatArrangementDetail building = new SeatArrangementDetail
                    {
                        BuildingName = dr["BuildingName"].ToString(),
                        Id = Convert.ToInt32(dr["Id"])
                    };
                    buildingList.Add(building);
                }
            }

            return buildingList;
        }


        public List<SeatArrangementDetail> GetFloorMaster()
        {

            List<SeatArrangementDetail> FloorList = new List<SeatArrangementDetail>();
            var dt = conn.ExecuteReader("GetFloors");

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SeatArrangementDetail building = new SeatArrangementDetail
                    {
                        FloorName = dr["FloorName"].ToString(),
                        Id = Convert.ToInt32(dr["Id"])
                    };
                    FloorList.Add(building);
                }
            }

            return FloorList;
        }


        public List<SelectListItem> GetBU(string buildingName = null, string floorName = null, string Wing = null, string vertical = null)
        {

            List<SelectListItem> BUList = new List<SelectListItem>();

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@BuildingName", SqlDbType = SqlDbType.VarChar, Value = buildingName },
                new SqlParameter { ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar, Value = floorName },
                new SqlParameter { ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar, Value = Wing },
                new SqlParameter { ParameterName = "@vertical", SqlDbType = SqlDbType.VarChar, Value = vertical },
             };


            var dt = conn.ExecuteReader("GetBU", param);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SelectListItem item = new SelectListItem();
                    item.Text = dr["BusinessUnit"].ToString();
                    item.Value = dr["BusinessUnit"].ToString();
                    BUList.Add(item);
                }
            }

            return BUList;
        }
        
        public List<SelectListItem> GetDepartment(string buildingName = null, string floorName = null, string Wing = null, string BU = null)
        {

            List<SelectListItem> BUList = new List<SelectListItem>();

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@BuildingName", SqlDbType = SqlDbType.VarChar, Value = buildingName },
                new SqlParameter { ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar, Value = floorName },
                new SqlParameter { ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar, Value = Wing },
                new SqlParameter { ParameterName = "@BU", SqlDbType = SqlDbType.VarChar, Value = BU },
             };


            var dt = conn.ExecuteReader("GetDepartment", param);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SelectListItem item = new SelectListItem();
                    item.Text = dr["Department"].ToString();
                    item.Value = dr["Department"].ToString();
                    BUList.Add(item);
                }
            }

            return BUList;
        }
        public List<SelectListItem> GetDepartment1(string buildingName = null, string floorName = null, string Wing = null, string BU = null,string Department=null)
        {

            List<SelectListItem> BUList = new List<SelectListItem>();

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@BuildingName", SqlDbType = SqlDbType.VarChar, Value = buildingName },
                new SqlParameter { ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar, Value = floorName },
                new SqlParameter { ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar, Value = Wing },
                new SqlParameter { ParameterName = "@BU", SqlDbType = SqlDbType.VarChar, Value = BU },
                new SqlParameter { ParameterName = "@Department", SqlDbType = SqlDbType.VarChar, Value = Department },
             };


            var dt = conn.ExecuteReader("GetDepartment1", param);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SelectListItem item = new SelectListItem();
                    item.Text = dr["Department1"].ToString();
                    item.Value = dr["Department1"].ToString();
                    BUList.Add(item);
                }
            }

            return BUList;
        }

        public List<SeatArrangementDetail> GetWingMaster()
        {

            List<SeatArrangementDetail> WingList = new List<SeatArrangementDetail>();
            var dt = conn.ExecuteReader("GetWings");

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SeatArrangementDetail building = new SeatArrangementDetail
                    {
                        WingName = dr["WingName"].ToString(),
                        Id = Convert.ToInt32(dr["Id"])
                    };
                    WingList.Add(building);
                }
            }

            return WingList;
        }


        public List<SeatArrangementDetail> GetTypes()
        {

            List<SeatArrangementDetail> TypeList = new List<SeatArrangementDetail>();
            var dt = conn.ExecuteReader("GetTopTypes");

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SeatArrangementDetail building = new SeatArrangementDetail
                    {
                        Type = dr["TypeName"].ToString(),
                        Id = Convert.ToInt32(dr["Id"])
                    };
                    TypeList.Add(building);
                }
            }

            return TypeList;
        }

        public List<SeatArrangementDetail> GetVertical(string buildingName = null, string floorName = null, string BuisnessUnit = null, string Wing = null)
        {

            List<SeatArrangementDetail> TypeList = new List<SeatArrangementDetail>();
            List<SqlParameter> param = new List<SqlParameter>()
            {
                    new SqlParameter {ParameterName = "@BuildingName", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName },
                    new SqlParameter {ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName },
                    new SqlParameter {ParameterName = "@BU", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(BuisnessUnit) ? (object)DBNull.Value : BuisnessUnit },
                    new SqlParameter {ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing },
             };

            var dt = conn.ExecuteReader("GetVerticals", param);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SeatArrangementDetail building = new SeatArrangementDetail
                    {
                        VerticalName = dr["Vertical"].ToString(),
                        // Id = Convert.ToInt32(dr["Id"])
                    };
                    TypeList.Add(building);
                }
            }
            return TypeList;
        }


        public List<SeatArrangementDetail> GetNotAllocatedSeats()
        {

            List<SeatArrangementDetail> TypeList = new List<SeatArrangementDetail>();
            List<SqlParameter> param = new List<SqlParameter>()
            {
            };

            var dt = conn.ExecuteReader("GetSeatsNotAllocated", param);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SeatArrangementDetail building = new SeatArrangementDetail
                    {
                        EmpDomailId = dr["EmpDomailId"].ToString(),
                        EmployeeName = dr["EmployeeName"].ToString(),
                        BusinessUnit = dr["BusinessUnit"].ToString(),
                        EmpSubGrpText = dr["EmpSubGrpText"].ToString(),
                        Grade = dr["Grade"].ToString(),
                        Department = dr["Department"].ToString(),
                        CoreDepartment = dr["CoreDepartment"].ToString(),
                        SubDepartment = dr["SubDepartment"].ToString()                      
                    };
                    TypeList.Add(building);
                }
            }
            return TypeList;
        }

        public List<SelectListItem> GetVerticalListItem(string buildingName = null, string floorName = null, string Wing = null, string BuisnessUnit = null)
        {

            List<SelectListItem> TypeList = new List<SelectListItem>();
            List<SqlParameter> param = new List<SqlParameter>()
            {
                    new SqlParameter {ParameterName = "@BuildingName", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName },
                    new SqlParameter {ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName },
                    new SqlParameter {ParameterName = "@BU", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(BuisnessUnit) ? (object)DBNull.Value : BuisnessUnit },
                    new SqlParameter {ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing },
             };

            var dt = conn.ExecuteReader("GetVerticals", param);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow dr = dt.Rows[i];
                    SelectListItem building = new SelectListItem
                    {
                        Value = dr["Vertical"].ToString(),
                        Text = dr["Vertical"].ToString(),
                        // Id = Convert.ToInt32(dr["Id"])
                    };
                    TypeList.Add(building);
                }
            }
            return TypeList;
        }



        //public List<SeatArrangementDetail> GetSeatsByBuilding(int buildingId)
        //{
        //    // Prepare the parameter for the stored procedure
        //    List<SqlParameter> lstparam = new List<SqlParameter>()
        //  {
        //  new SqlParameter("@BuildingId", buildingId) // Ensure the BuildingName parameter is correctly passed
        //};

        //    List<SeatArrangementDetail> seatList = new List<SeatArrangementDetail>();

        //    // Execute the stored procedure with the parameter
        //    var dt = obj.ExecuteReader("GetSeatsByBuilding", lstparam); // Assume "obj" is your data access helper

        //    try
        //    {
        //        if (dt.Rows.Count > 0)
        //        {
        //            for (int i = 0; i < dt.Rows.Count; i++)
        //            {
        //                DataRow dr = dt.Rows[i];

        //                // Map the database fields to the SeatArrangementDetail object
        //                SeatArrangementDetail seatDetail = new SeatArrangementDetail
        //                {
        //                    Id = Convert.ToInt32(dr["Id"]),
        //                    EmpDomailId = dr["EmpDomailId"].ToString(),
        //                    EmployeeName = dr["EmployeeName"].ToString(),
        //                    BuildingName = dr["BuildingName"].ToString(),
        //                    FloorName = dr["FloorName"].ToString(),
        //                    Wing = dr["Wing"].ToString(),
        //                    Vacant = dr["Vacant"].ToString(),
        //                    AllocatedNumberWS = dr["AllocatedNumberWS"].ToString(),
        //                    Location = dr["Location"].ToString(),
        //                    BusinessUnit = dr["BusinessUnit"].ToString(),
        //                    Type = dr["Type"].ToString(),
        //                    Department1 = dr["Department1"].ToString(),
        //                    Department2 = dr["Department2"].ToString(),
        //                    CreatedOn = Convert.ToDateTime(dr["CreateddOn"]),
        //                    IsOccupied = Convert.ToBoolean(dr["IsOccupied"])
        //                };

        //                seatList.Add(seatDetail);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message); // Handle exceptions (consider logging)
        //    }

        //    return seatList;
        //}

        public List<SeatArrangementDetail> filterChairsBybuilding(string buildingId, string floorName, string BuisnessUnit, string Wing, string Vertical)
        {
            List<SeatArrangementDetail> seatArrangementDetails = new List<SeatArrangementDetail>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                try
                {

                    // Open the connection
                    connection.Open();

                    // Create a command to execute the stored procedure
                    using (var command = new SqlCommand("GetSeatsByBuildingWithWing", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the required parameters
                        //command.Parameters.AddWithValue("@BuildingId", buildingId);
                        //command.Parameters.AddWithValue("@FloorName", floorName);
                        //command.Parameters.AddWithValue("@BusinessUnit", BuisnessUnit);
                        command.Parameters.AddWithValue("@BuildingId", string.IsNullOrEmpty(buildingId) ? (object)DBNull.Value : buildingId);
                        command.Parameters.AddWithValue("@FloorName", string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName);
                        command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(BuisnessUnit) ? (object)DBNull.Value : BuisnessUnit);
                        command.Parameters.AddWithValue("@Wing", string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing);
                        command.Parameters.AddWithValue("@Vertical", string.IsNullOrEmpty(Vertical) ? (object)DBNull.Value : Vertical);


                        // Execute the reader to fetch data
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Create a new instance of SeatArrangementDetail
                                var detail = new SeatArrangementDetail
                                {
                                    Id = reader.GetInt64(reader.GetOrdinal("Id")),
                                    EmpDomailId = reader.IsDBNull(reader.GetOrdinal("EmpDomailId")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpDomailId")),
                                    EmployeeName = reader.IsDBNull(reader.GetOrdinal("EmployeeName")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmployeeName")),
                                    BuildingName = reader.IsDBNull(reader.GetOrdinal("BuildingName")) ? string.Empty : reader.GetString(reader.GetOrdinal("BuildingName")),
                                    FloorName = reader.IsDBNull(reader.GetOrdinal("FloorName")) ? string.Empty : reader.GetString(reader.GetOrdinal("FloorName")),
                                    Wing = reader.IsDBNull(reader.GetOrdinal("Wing")) ? string.Empty : reader.GetString(reader.GetOrdinal("Wing")),
                                    Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? string.Empty : reader.GetString(reader.GetOrdinal("Type")),
                                    AllocatedNumberWS = reader.IsDBNull(reader.GetOrdinal("AllocatedNumberWS")) ? string.Empty : reader.GetString(reader.GetOrdinal("AllocatedNumberWS")),
                                    Vacant = reader.IsDBNull(reader.GetOrdinal("Vacant")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vacant")),
                                    Location = reader.IsDBNull(reader.GetOrdinal("Location")) ? string.Empty : reader.GetString(reader.GetOrdinal("Location")),
                                    BusinessUnit = reader.IsDBNull(reader.GetOrdinal("BusinessUnit")) ? string.Empty : reader.GetString(reader.GetOrdinal("BusinessUnit")),
                                    VerticalName = reader.IsDBNull(reader.GetOrdinal("Vertical")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vertical")),
                                    Department1 = reader.IsDBNull(reader.GetOrdinal("Department1")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department1")),
                                    Department2 = reader.IsDBNull(reader.GetOrdinal("Department2")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department2")),
                                    Department = reader.IsDBNull(reader.GetOrdinal("Department")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department")),
                                    EmpType = reader.IsDBNull(reader.GetOrdinal("EmpType")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpType")),
                                    IsOccupied = reader.IsDBNull(reader.GetOrdinal("IsOccupied")) ? false : reader.GetBoolean(reader.GetOrdinal("IsOccupied")),
                                    CreatedOn = reader.IsDBNull(reader.GetOrdinal("CreateddOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreateddOn"))
                                };

                                // Add the detail to the list
                                seatArrangementDetails.Add(detail);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return seatArrangementDetails;
        }

        public List<SeatArrangementDetail> filterChairsBybuildingvertical(string buildingId, string floorName, string BuisnessUnit, string Wing, string vertical)
        {
            List<SeatArrangementDetail> seatArrangementDetails = new List<SeatArrangementDetail>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                try
                {
                    // Open the connection
                    connection.Open();

                    // Create a command to execute the stored procedure
                    using (var command = new SqlCommand("GetSeatsByBuildingWithWing", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add the required parameters
                        //command.Parameters.AddWithValue("@BuildingId", buildingId);
                        //command.Parameters.AddWithValue("@FloorName", floorName);
                        //command.Parameters.AddWithValue("@BusinessUnit", BuisnessUnit);
                        command.Parameters.AddWithValue("@BuildingId", string.IsNullOrEmpty(buildingId) ? (object)DBNull.Value : buildingId);
                        command.Parameters.AddWithValue("@FloorName", string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName);
                        command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(BuisnessUnit) ? (object)DBNull.Value : BuisnessUnit);
                        command.Parameters.AddWithValue("@Wing", string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing);
                        command.Parameters.AddWithValue("@Vertical", string.IsNullOrEmpty(vertical) ? (object)DBNull.Value : vertical);


                        // Execute the reader to fetch data
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Create a new instance of SeatArrangementDetail
                                var detail = new SeatArrangementDetail
                                {
                                    Id = reader.GetInt64(reader.GetOrdinal("Id")),
                                    EmpDomailId = reader.IsDBNull(reader.GetOrdinal("EmpDomailId")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpDomailId")),
                                    EmployeeName = reader.IsDBNull(reader.GetOrdinal("EmployeeName")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmployeeName")),
                                    BuildingName = reader.IsDBNull(reader.GetOrdinal("BuildingName")) ? string.Empty : reader.GetString(reader.GetOrdinal("BuildingName")),
                                    FloorName = reader.IsDBNull(reader.GetOrdinal("FloorName")) ? string.Empty : reader.GetString(reader.GetOrdinal("FloorName")),
                                    Wing = reader.IsDBNull(reader.GetOrdinal("Wing")) ? string.Empty : reader.GetString(reader.GetOrdinal("Wing")),
                                    Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? string.Empty : reader.GetString(reader.GetOrdinal("Type")),
                                    AllocatedNumberWS = reader.IsDBNull(reader.GetOrdinal("AllocatedNumberWS")) ? string.Empty : reader.GetString(reader.GetOrdinal("AllocatedNumberWS")),
                                    Vacant = reader.IsDBNull(reader.GetOrdinal("Vacant")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vacant")),
                                    Location = reader.IsDBNull(reader.GetOrdinal("Location")) ? string.Empty : reader.GetString(reader.GetOrdinal("Location")),
                                    BusinessUnit = reader.IsDBNull(reader.GetOrdinal("BusinessUnit")) ? string.Empty : reader.GetString(reader.GetOrdinal("BusinessUnit")),
                                    Department1 = reader.IsDBNull(reader.GetOrdinal("Department1")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department1")),
                                    Department2 = reader.IsDBNull(reader.GetOrdinal("Department2")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department2")),
                                    Department = reader.IsDBNull(reader.GetOrdinal("Department")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department")),
                                    EmpType = reader.IsDBNull(reader.GetOrdinal("EmpType")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpType")),
                                    IsOccupied = reader.IsDBNull(reader.GetOrdinal("IsOccupied")) ? false : reader.GetBoolean(reader.GetOrdinal("IsOccupied")),
                                    CreatedOn = reader.IsDBNull(reader.GetOrdinal("CreateddOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreateddOn"))
                                };

                                // Add the detail to the list
                                seatArrangementDetails.Add(detail);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return seatArrangementDetails;
        }

        public List<SeatArrangementDetail> FilterChairsByBuildingAdmin(string buildingId, string floorName, string businessUnit, string wing)
        {
            List<SeatArrangementDetail> seatArrangementDetails = new List<SeatArrangementDetail>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = new SqlCommand("GetSeatsByBuildingWithWing_Admin", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@BuildingId", string.IsNullOrEmpty(buildingId) ? (object)DBNull.Value : buildingId);
                        command.Parameters.AddWithValue("@FloorName", string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName);
                        command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(businessUnit) ? (object)DBNull.Value : businessUnit);
                        command.Parameters.AddWithValue("@Wing", string.IsNullOrEmpty(wing) ? (object)DBNull.Value : wing);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var detail = new SeatArrangementDetail
                                {
                                    Id = reader.GetInt64(reader.GetOrdinal("Id")),
                                    EmpDomailId = reader.IsDBNull(reader.GetOrdinal("EmpDomailId")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpDomailId")),
                                    EmployeeName = reader.IsDBNull(reader.GetOrdinal("EmployeeName")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmployeeName")),
                                    BuildingName = reader.IsDBNull(reader.GetOrdinal("BuildingName")) ? string.Empty : reader.GetString(reader.GetOrdinal("BuildingName")),
                                    FloorName = reader.IsDBNull(reader.GetOrdinal("FloorName")) ? string.Empty : reader.GetString(reader.GetOrdinal("FloorName")),
                                    Wing = reader.IsDBNull(reader.GetOrdinal("Wing")) ? string.Empty : reader.GetString(reader.GetOrdinal("Wing")),
                                    Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? string.Empty : reader.GetString(reader.GetOrdinal("Type")),
                                    AllocatedNumberWS = reader.IsDBNull(reader.GetOrdinal("AllocatedNumberWS")) ? string.Empty : reader.GetString(reader.GetOrdinal("AllocatedNumberWS")),
                                    Vacant = reader.IsDBNull(reader.GetOrdinal("Vacant")) ? string.Empty : reader.GetString(reader.GetOrdinal("Vacant")),
                                    Location = reader.IsDBNull(reader.GetOrdinal("Location")) ? string.Empty : reader.GetString(reader.GetOrdinal("Location")),
                                    BusinessUnit = reader.IsDBNull(reader.GetOrdinal("BusinessUnit")) ? string.Empty : reader.GetString(reader.GetOrdinal("BusinessUnit")),
                                    Department1 = reader.IsDBNull(reader.GetOrdinal("Department1")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department1")),
                                    Department2 = reader.IsDBNull(reader.GetOrdinal("Department2")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department2")),
                                    Department = reader.IsDBNull(reader.GetOrdinal("Department")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department")),

                                    VerticalName = reader.IsDBNull(reader.GetOrdinal("Department")) ? string.Empty : reader.GetString(reader.GetOrdinal("Department")),
                                    SFT = reader.IsDBNull(reader.GetOrdinal("SFT")) ? string.Empty : reader.GetString(reader.GetOrdinal("SFT")),
                                    SFTWithCA = reader.IsDBNull(reader.GetOrdinal("SFTWithCA")) ? string.Empty : reader.GetString(reader.GetOrdinal("SFTWithCA")),
                                    SFTCostAllo = reader.IsDBNull(reader.GetOrdinal("SFTCostAllo")) ? string.Empty : reader.GetString(reader.GetOrdinal("SFTCostAllo")),
                                    Grade = reader.IsDBNull(reader.GetOrdinal("Grade")) ? string.Empty : reader.GetString(reader.GetOrdinal("Grade")),
                                    CostCenter = reader.IsDBNull(reader.GetOrdinal("CostCenter")) ? string.Empty : reader.GetString(reader.GetOrdinal("CostCenter")),
                                    EmpSubGrpText = reader.IsDBNull(reader.GetOrdinal("EmpSubGrpText")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpSubGrpText")),
                                    CCDescription = reader.IsDBNull(reader.GetOrdinal("CCDescription")) ? string.Empty : reader.GetString(reader.GetOrdinal("CCDescription")),

                                    EmpType = reader.IsDBNull(reader.GetOrdinal("EmpType")) ? string.Empty : reader.GetString(reader.GetOrdinal("EmpType")),
                                    IsOccupied = reader.IsDBNull(reader.GetOrdinal("IsOccupied")) ? false : reader.GetBoolean(reader.GetOrdinal("IsOccupied")),
                                    CreatedOn = reader.IsDBNull(reader.GetOrdinal("CreateddOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreateddOn"))
                                };

                                seatArrangementDetails.Add(detail);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return seatArrangementDetails;
        }


        public DataTable GetFilterSeatDataForReport(string buildingId, string floorName, string BuisnessUnit, string Wing, string Vertical)
        {

            string sp_name = "[GetSeatsByBuildingWithWingForDump]";
            List<SqlParameter> param = new List<SqlParameter>()
            {
                    new SqlParameter {ParameterName = "@BuildingId", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(buildingId) ? (object)DBNull.Value : buildingId },
                    new SqlParameter {ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName },
                    new SqlParameter {ParameterName = "@BusinessUnit", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(BuisnessUnit) ? (object)DBNull.Value : BuisnessUnit },
                    new SqlParameter {ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing },
                    new SqlParameter {ParameterName = "@Vertical", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(Vertical) ? (object)DBNull.Value : Vertical }
                };


            var dt = conn.ExecuteReader(sp_name, param);

            return dt;
        }

        public DataTable GetExcelReport()
        {

            string sp_name = "[sp_GetEmpSeatMgtData]";
            List<SqlParameter> param = new List<SqlParameter>()
            {
                //new SqlParameter {ParameterName = "@BuildingId", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(buildingId) ? (object)DBNull.Value : buildingId },
                //new SqlParameter {ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName },
                //new SqlParameter {ParameterName = "@BusinessUnit", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(BuisnessUnit) ? (object)DBNull.Value : BuisnessUnit },
                //new SqlParameter {ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar,Value = string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing }
            };


            var dt = conn.ExecuteReader(sp_name, param);

            return dt;
        }


        public List<SeatArrangementDetail> GetSeatStatusCounts(string buildingName = null, string floorName = null, string businessUnit = null, string Wing = null, string vertical = null, string SpName = "")
        {
            List<SeatArrangementDetail> seatArrangementDetails = new List<SeatArrangementDetail>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand(SpName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BuildingName", string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName);
                    command.Parameters.AddWithValue("@FloorName", string.IsNullOrEmpty(floorName) ? (object)DBNull.Value : floorName);
                    command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(businessUnit) ? (object)DBNull.Value : businessUnit);
                    command.Parameters.AddWithValue("@Wing", string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing);
                    command.Parameters.AddWithValue("@Vertical", string.IsNullOrEmpty(vertical) ? (object)DBNull.Value : vertical);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new SeatArrangementDetail
                            {
                                Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? "NA" : reader["Type"].ToString(),
                                SeatCount = reader["SeatCount"].ToString(),
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }

        public List<SeatArrangementDetail> GetSeatStatusCountsForTable(string SpName = "", string buildingName = "")
        {
            List<SeatArrangementDetail> seatArrangementDetails = new List<SeatArrangementDetail>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand(SpName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    //command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(type) ? (object)DBNull.Value : type);
                    command.Parameters.AddWithValue("@BuildingName", string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new SeatArrangementDetail
                            {
                                Type = reader.IsDBNull(reader.GetOrdinal("Type")) ? "NA" : reader["Type"].ToString(),
                                BuildingName = reader.IsDBNull(reader.GetOrdinal("BuildingName")) ? "NA" : reader["BuildingName"].ToString(),
                                SeatCount = reader["SeatCount"].ToString(),
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }

        public List<AreaDetails> GetAreaDetails()
        {
            List<AreaDetails> seatArrangementDetails = new List<AreaDetails>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand("GetArea", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    //command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(type) ? (object)DBNull.Value : type);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new AreaDetails
                            {
                                Building = reader.IsDBNull(reader.GetOrdinal("BuildingName")) ? "NA" : reader["BuildingName"].ToString(),
                                Floor = reader["Floor"].ToString(),
                                Wing = reader["Wing"].ToString(),
                                Carpet = reader["Carpet"].ToString(),
                                Saleable = reader["SaleAble"].ToString(),
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }


        public List<SeatCountModel> GetSeatStatusCountsConsolidated(string SpName = "", string buildingName = "")
        {
            List<SeatCountModel> seatArrangementDetails = new List<SeatCountModel>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand(SpName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    //command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(type) ? (object)DBNull.Value : type);
                    command.Parameters.AddWithValue("@BuildingName", string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new SeatCountModel
                            {
                                BuildingName = GetSafeString(reader, "BuildingName"),
                                BU = GetSafeString(reader, "BusinessUnit"),
                                Vertical = GetSafeString(reader, "Vertical"),
                                Department  = GetSafeString(reader, "Department"),
                                Department1 = GetSafeString(reader, "Department1"),
                                Department2 = GetSafeString(reader, "Department2"),
                                Department3 = GetSafeString(reader, "Department3"),
                                Department4 = GetSafeString(reader, "Department4"),
                                Department5 = GetSafeString(reader, "Department5"),
                                Cubical = GetSafeInt(reader, "Cubical"),
                                MC = GetSafeInt(reader, "MC"),
                                LC = GetSafeInt(reader, "LC"),
                                BR = GetSafeInt(reader, "BR"),
                                MR = GetSafeInt(reader, "MR"),
                                WS = GetSafeInt(reader, "WS"),
                                Communication_Room = GetSafeInt(reader, "Communication Room"),
                                Room_visitor = GetSafeInt(reader, "Room visitor"),
                                CC_TV_Room = GetSafeInt(reader, "CC TV Room"),
                                Utility = GetSafeInt(reader, "Utility")
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }


        public List<SeatCountModel> GetSeatStatusCountsConsolidatedBasedFilter(string SpName = "", string buildingName = "",string floor="",string Wing="",string BU="", string Department = "", string Department1 = "")
        {
            List<SeatCountModel> seatArrangementDetails = new List<SeatCountModel>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand(SpName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    //command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(type) ? (object)DBNull.Value : type);
                    command.Parameters.AddWithValue("@BuildingName", string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName);
                    command.Parameters.AddWithValue("@FloorName", string.IsNullOrEmpty(floor) ? (object)DBNull.Value : floor);
                    command.Parameters.AddWithValue("@Wing", string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing);
                    command.Parameters.AddWithValue("@BU", string.IsNullOrEmpty(BU) ? (object)DBNull.Value : BU);
                    command.Parameters.AddWithValue("@Department", string.IsNullOrEmpty(Department) ? (object)DBNull.Value : Department);
                    command.Parameters.AddWithValue("@Department1", string.IsNullOrEmpty(Department1) ? (object)DBNull.Value : Department1);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new SeatCountModel
                            {
                                BuildingName = GetSafeString(reader, "BuildingName"),
                                FloorName = GetSafeString(reader, "FloorName"),
                                Wing = GetSafeString(reader, "Wing"),
                                BU = GetSafeString(reader, "BusinessUnit"),
                                EmployeeName = GetSafeString(reader, "EmployeeName"),
                                Vertical = GetSafeString(reader, "Vertical"),
                                Department = GetSafeString(reader, "Department"),
                                Department1 = GetSafeString(reader, "Department1"),
                                Department2 = GetSafeString(reader, "Department2"),
                                Department3 = GetSafeString(reader, "Department3"),
                                Department4 = GetSafeString(reader, "Department4"),
                                Department5 = GetSafeString(reader, "Department5"),
                                Cubical = GetSafeInt(reader, "Cubical"),
                                MC = GetSafeInt(reader, "MC"),
                                LC = GetSafeInt(reader, "LC"),
                                BR = GetSafeInt(reader, "BR"),
                                MR = GetSafeInt(reader, "MR"),
                                WS = GetSafeInt(reader, "WS"),
                                Communication_Room = GetSafeInt(reader, "Communication Room"),
                                Room_visitor = GetSafeInt(reader, "Room visitor"),
                                CC_TV_Room = GetSafeInt(reader, "CC TV Room"),
                                Utility = GetSafeInt(reader, "Utility"),
                                Total = GetSafeInt(reader, "Total")
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }




        public List<SeatCountModel> GetSeatStatusCountsConsolidatedBasedFilterAmount(string SpName = "", string buildingName = "", string floor = "", string Wing = "", string BU = "", string Department = "", string Department1 = "")
        {
            List<SeatCountModel> seatArrangementDetails = new List<SeatCountModel>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand(SpName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    //command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(type) ? (object)DBNull.Value : type);
                    command.Parameters.AddWithValue("@BuildingName", string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName);
                    command.Parameters.AddWithValue("@FloorName", string.IsNullOrEmpty(floor) ? (object)DBNull.Value : floor);
                    command.Parameters.AddWithValue("@Wing", string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing);
                    command.Parameters.AddWithValue("@BU", string.IsNullOrEmpty(BU) ? (object)DBNull.Value : BU);
                    command.Parameters.AddWithValue("@Department", string.IsNullOrEmpty(Department) ? (object)DBNull.Value : Department);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new SeatCountModel
                            {
                                BuildingName = GetSafeString(reader, "BuildingName"),
                                FloorName = GetSafeString(reader, "FloorName"),
                                Wing = GetSafeString(reader, "Wing"),
                                BU = GetSafeString(reader, "BusinessUnit"),                               
                                Department = GetSafeString(reader, "Department"),
                                Type = GetSafeString(reader, "Type"),
                                TotalSeat = GetSafeInt(reader, "TotalSeat"),
                                SFT = GetSafeInt(reader, "SFT"),
                                TotalAmount = GetSafeLong(reader, "TotalAmount")
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }

        private static bool ColumnExists(SqlDataReader reader, string columnName)
        {
            // Check if the column exists by iterating through reader columns
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static string GetSafeString(SqlDataReader reader, string columnName)
        {
            // Check if column exists and is not null
            if (ColumnExists(reader, columnName) && !reader.IsDBNull(reader.GetOrdinal(columnName)))
            {
                return reader[columnName].ToString();
            }
            return ""; // Fallback value
        }

        private static int GetSafeInt(SqlDataReader reader, string columnName)
        {
            // Check if column exists and is not null
            if (ColumnExists(reader, columnName) && !reader.IsDBNull(reader.GetOrdinal(columnName)))
            {
                return Convert.ToInt32(reader[columnName]);
            }
            return 0; // Fallback value
        }

        private static long GetSafeLong(SqlDataReader reader, string columnName)
        {
            // Check if column exists and is not null
            if (ColumnExists(reader, columnName) && !reader.IsDBNull(reader.GetOrdinal(columnName)))
            {
                return Convert.ToInt64(reader[columnName]);
            }
            return 0; // Fallback value
        }


        public List<SeatCountModel> GetSeatCountsConsolidatedByBU(string SpName = "", string buildingName = "")
        {
            List<SeatCountModel> seatArrangementDetails = new List<SeatCountModel>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand(SpName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    //command.Parameters.AddWithValue("@BusinessUnit", string.IsNullOrEmpty(type) ? (object)DBNull.Value : type);
                    command.Parameters.AddWithValue("@BuildingName", string.IsNullOrEmpty(buildingName) ? (object)DBNull.Value : buildingName);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new SeatCountModel
                            {
                                BuildingName = reader.IsDBNull(reader.GetOrdinal("BuildingName")) ? "NA" : reader["BuildingName"].ToString(),
                                Cubical = Convert.ToInt32(reader["Cubical"].ToString()),
                                MC = Convert.ToInt32(reader["MC"].ToString()),
                                LC = Convert.ToInt32(reader["LC"].ToString()),
                                BR = Convert.ToInt32(reader["BR"].ToString()),
                                MR = Convert.ToInt32(reader["MR"].ToString()),
                                WS = Convert.ToInt32(reader["WS"].ToString())
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }

        public List<Legends> GetLegends(string BuildingName, string Floor, string Wing, string BU, string vertical)
        {
            List<Legends> seatArrangementDetails = new List<Legends>();

            using (var connection = SeatMgtSys.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand("GetLegends", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BuildingName", string.IsNullOrEmpty(BuildingName) ? (object)DBNull.Value : BuildingName);
                    command.Parameters.AddWithValue("@FloorName", string.IsNullOrEmpty(Floor) ? (object)DBNull.Value : Floor);
                    command.Parameters.AddWithValue("@Wing", string.IsNullOrEmpty(Wing) ? (object)DBNull.Value : Wing);
                    command.Parameters.AddWithValue("@BU", string.IsNullOrEmpty(BU) ? (object)DBNull.Value : BU);
                    command.Parameters.AddWithValue("@vertical", string.IsNullOrEmpty(vertical) ? (object)DBNull.Value : vertical);


                    var detailVacant = new Legends
                    {
                        Color = "#ff0000",
                        BU = "Vacant",
                    };
                    seatArrangementDetails.Add(detailVacant);

                    var detailMR = new Legends
                    {
                        Color = "#9400d3",
                        BU = "MR (Meeting Room) / BR (Board Room)",
                    };
                    seatArrangementDetails.Add(detailMR);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detail = new Legends
                            {
                                Color = reader.IsDBNull(reader.GetOrdinal("ColorCode")) ? "NA" : reader["ColorCode"].ToString(),
                                BU = reader.IsDBNull(reader.GetOrdinal("BU")) ? "NA" : reader["BU"].ToString(),
                            };

                            seatArrangementDetails.Add(detail);
                        }
                    }
                }
            }

            // Log the number of records fetched
            Debug.WriteLine($"Records fetched: {seatArrangementDetails.Count}");

            return seatArrangementDetails;
        }



        public long DeleteSeatnum(int Id)
        {
            long result = 0;

            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
             new SqlParameter { ParameterName = "ID", SqlDbType = SqlDbType.Int, Value = Id },
             };

            try
            {
                result = conn.ExecuteScalar("DeleteEmpSeatById", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in DeleteSeatnum: " + ex.Message);
                throw;
            }

            return result;
        }

        public long updateSeatnumber(SeatArrangementDetail model)
        {
            long result = 0;

            // Create SQL parameters
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = model.Id },
                new SqlParameter { ParameterName = "@EmpCode", SqlDbType = SqlDbType.NVarChar, Value = model.EmpDomailId },
                new SqlParameter { ParameterName = "@Name", SqlDbType = SqlDbType.NVarChar, Value = model.EmployeeName },
                new SqlParameter { ParameterName = "@Grade", SqlDbType = SqlDbType.NVarChar, Value = model.Grade },
                new SqlParameter { ParameterName = "@EmpSubGrpText", SqlDbType = SqlDbType.NVarChar, Value = model.EmpSubGrpText },
                new SqlParameter { ParameterName = "@EmpType", SqlDbType = SqlDbType.NVarChar, Value = model.EmpType },
                new SqlParameter { ParameterName = "@BU", SqlDbType = SqlDbType.NVarChar, Value = model.BusinessUnit },
                new SqlParameter { ParameterName = "@Vertical", SqlDbType = SqlDbType.NVarChar, Value = model.VerticalName },
                new SqlParameter { ParameterName = "@CostCenter", SqlDbType = SqlDbType.NVarChar, Value = model.CostCenter },
                new SqlParameter { ParameterName = "@CCDescription", SqlDbType = SqlDbType.NVarChar, Value = model.CCDescription },
                new SqlParameter { ParameterName = "@SFT", SqlDbType = SqlDbType.NVarChar, Value = model.SFT },
                new SqlParameter { ParameterName = "@SFTWithCA", SqlDbType = SqlDbType.NVarChar, Value = model.SFTWithCA },
                new SqlParameter { ParameterName = "@SFTCostAllo", SqlDbType = SqlDbType.NVarChar, Value = model.SFTCostAllo },
                new SqlParameter { ParameterName = "@Department", SqlDbType = SqlDbType.NVarChar, Value = model.Department },
                new SqlParameter { ParameterName = "@Department1", SqlDbType = SqlDbType.NVarChar, Value = model.Department1 },
                new SqlParameter { ParameterName = "@AllocatedNumberWS", SqlDbType = SqlDbType.NVarChar, Value = model.AllocatedNumberWS },
                new SqlParameter { ParameterName = "@Type", SqlDbType = SqlDbType.NVarChar, Value = model.Type }
            };

            try
            {
                result = conn.ExecuteScalar("sp_UpdateEmpSeatMgtData", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }
        
        public long InsertSeat(SeatArrangementDetail model)
        {
            long result = 0;

            // Create SQL parameters
            List<SqlParameter> lstparam = new List<SqlParameter>()
            {
                new SqlParameter { ParameterName = "@EmpCode", SqlDbType = SqlDbType.NVarChar, Value = model.EmpDomailId },
                new SqlParameter { ParameterName = "@Name", SqlDbType = SqlDbType.NVarChar, Value = model.EmployeeName },
                new SqlParameter { ParameterName = "@Department", SqlDbType = SqlDbType.NVarChar, Value = model.Department },
                new SqlParameter { ParameterName = "@Department1", SqlDbType = SqlDbType.NVarChar, Value = model.Department1 },
                new SqlParameter { ParameterName = "@Grade", SqlDbType = SqlDbType.NVarChar, Value = model.Grade },
                new SqlParameter { ParameterName = "@EmpSubGrpText", SqlDbType = SqlDbType.NVarChar, Value = model.EmpSubGrpText },
                new SqlParameter { ParameterName = "@EmpType", SqlDbType = SqlDbType.NVarChar, Value = model.EmpType },
                new SqlParameter { ParameterName = "@BU", SqlDbType = SqlDbType.NVarChar, Value = model.BusinessUnit },
                new SqlParameter { ParameterName = "@Vertical", SqlDbType = SqlDbType.NVarChar, Value = model.VerticalName },
                new SqlParameter { ParameterName = "@CostCenter", SqlDbType = SqlDbType.NVarChar, Value = model.CostCenter },
                new SqlParameter { ParameterName = "@CCDescription", SqlDbType = SqlDbType.NVarChar, Value = model.CCDescription },
                new SqlParameter { ParameterName = "@SFT", SqlDbType = SqlDbType.NVarChar, Value = model.SFT },
                new SqlParameter { ParameterName = "@SFTWithCA", SqlDbType = SqlDbType.NVarChar, Value = model.SFTWithCA },
                new SqlParameter { ParameterName = "@SFTCostAllo", SqlDbType = SqlDbType.NVarChar, Value = model.SFTCostAllo },
                new SqlParameter { ParameterName = "@BuildingName", SqlDbType = SqlDbType.NVarChar, Value = model.SFTCostAllo },
                new SqlParameter { ParameterName = "@FloorName", SqlDbType = SqlDbType.NVarChar, Value = model.SFTCostAllo },
                new SqlParameter { ParameterName = "@Wing", SqlDbType = SqlDbType.NVarChar, Value = model.SFTCostAllo },                
                new SqlParameter { ParameterName = "@AllocatedNumberWS", SqlDbType = SqlDbType.NVarChar, Value = model.AllocatedNumberWS },
                new SqlParameter { ParameterName = "@Type", SqlDbType = SqlDbType.NVarChar, Value = model.Type }
            };

            try
            {
                result = conn.ExecuteScalar("sp_InsertEmpSeatMgtData", lstparam);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public SeatArrangementDetail GetSeatById(long Id)
        {
            SeatArrangementDetail seatDetails = new SeatArrangementDetail();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
             new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = Id }
             };

            var dt = conn.ExecuteReader("GetEmpSeatAllDataById", lstparam);

            try
            {
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];  // Get the first row (seat details for the given ID)

                    if (dr != null)
                    {
                        seatDetails.Id = Convert.ToInt64(dr["Id"].ToString());
                        seatDetails.EmpDomailId = dr["EmpDomailId"] != DBNull.Value ? dr["EmpDomailId"].ToString() : "";
                        seatDetails.EmployeeName = dr["EmployeeName"] != DBNull.Value ? dr["EmployeeName"].ToString() : "";
                        seatDetails.BuildingName = dr["BuildingName"] != DBNull.Value ? dr["BuildingName"].ToString() : "";
                        seatDetails.FloorName = dr["FloorName"] != DBNull.Value ? dr["FloorName"].ToString() : "";
                        seatDetails.Wing = dr["Wing"] != DBNull.Value ? dr["Wing"].ToString() : "";
                        seatDetails.BusinessUnit = dr["BusinessUnit"] != DBNull.Value ? dr["BusinessUnit"].ToString() : "";
                        seatDetails.AllocatedNumberWS = dr["AllocatedNumberWS"] != DBNull.Value ? dr["AllocatedNumberWS"].ToString() : "";
                        seatDetails.Type = dr["Type"] != DBNull.Value ? dr["Type"].ToString() : "";
                        seatDetails.Location = dr["Location"] != DBNull.Value ? dr["Location"].ToString() : "";
                        seatDetails.IsOccupied = dr["IsOccupied"] != DBNull.Value ? Convert.ToBoolean(dr["IsOccupied"]) : false;
                        seatDetails.Department = dr["Department"] != DBNull.Value ? dr["Department"].ToString() : "";
                        seatDetails.Department1 = dr["Department1"] != DBNull.Value ? dr["Department1"].ToString() : "";
                        seatDetails.VerticalName = dr["Vertical"] != DBNull.Value ? dr["Vertical"].ToString() : "";
                        seatDetails.SFT = dr["SFT"] != DBNull.Value ? dr["SFT"].ToString() : "";
                        seatDetails.SFTCostAllo = dr["SFTCostAllo"] != DBNull.Value ? dr["SFTCostAllo"].ToString() : "";
                        seatDetails.SFTWithCA = dr["SFTWithCA"] != DBNull.Value ? dr["SFTWithCA"].ToString() : "";
                        seatDetails.Grade = dr["Grade"] != DBNull.Value ? dr["Grade"].ToString() : "";
                        seatDetails.CostCenter = dr["CostCenter"] != DBNull.Value ? dr["CostCenter"].ToString() : "";
                        seatDetails.EmpSubGrpText = dr["EmpSubGrpText"] != DBNull.Value ? dr["EmpSubGrpText"].ToString() : "";
                        seatDetails.CCDescription = dr["CCDescription"] != DBNull.Value ? dr["CCDescription"].ToString() : "";
                        seatDetails.EmpType = dr["EmpType"] != DBNull.Value ? dr["EmpType"].ToString() : "";
                    }
                }
            }
            
            catch (Exception e)
            {

            }

            return seatDetails;
        }
        public UserInfo GetAdmin(string domainId)
        {
            UserInfo usr = new UserInfo();
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@DomainId", SqlDbType.NVarChar) { Value = domainId }
         };

            // Assume `objDb` is an instance of a database helper class with an ExecuteReader method
            var dt = conn.ExecuteReader("IsUserAdmin", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                usr.DomainID = dr["DomainId"].ToString();
                usr.Name = dr["Name"].ToString();
                usr.EmailId = dr["EmailId"].ToString();
                usr.IsAdmin = dr["IS_ADMIN"] != DBNull.Value && Convert.ToBoolean(dr["IS_ADMIN"]);
            }
            return usr;
        }

        public long updateVaccantnumber(SeatArrangementDetail model)
        {
            long result = 0;

            // Create SQL parameters with correct data types matching the updated SP
            List<SqlParameter> lstparam = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@Id", SqlDbType = SqlDbType.BigInt, Value = model.Id }  // Assuming Id is INT
            };

            try
            {
                // Execute the stored procedure using lstparam as a List
                result = (long)conn.ExecuteScalar("MarkSeatAsVacant", lstparam);  // lstparam is used directly
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public List<SelectListItem> GetEmpType()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            SelectListItem selectListItem = new SelectListItem();
            selectListItem.Text = "Suzlon";
            selectListItem.Value = "Suzlon";
            list.Add(selectListItem);

            SelectListItem selectListItemOffRole = new SelectListItem();
            selectListItemOffRole.Text = "Off Role";
            selectListItemOffRole.Value = "Off Role";
            list.Add(selectListItemOffRole);

            return list;

        }

        public DataTable GetDT(string sp_name)
        {
            List<SqlParameter> param = new List<SqlParameter>()
            {
            };
            var dt = conn.ExecuteReader(sp_name, param);
            return dt;
        }
        
        public DataTable GetDTParam(string sp_name, List<SqlParameter> param)
        {
           var dt = conn.ExecuteReader(sp_name, param);
            return dt;
        }

    }


}
