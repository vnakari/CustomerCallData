using Microsoft.Data.SqlClient;
using System.Data;
using CustomerCallData.Data;
using CustomerCallData.Models;

namespace CustomerCallData.Services
{
    public class CustomercallsService
    {
        private readonly IConfiguration _configuration;

        public CustomercallsService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<CustomerCall>> GetCustomerCallCountAsync()
        {
            var callstotal = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCustomerCallCounts", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    callstotal.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        DataSourceSequence = reader.GetInt32(1),
                                        PBXVendor = reader.GetString(2),
                                        CallDate = reader.GetDateTime(3), 
                                        TotalCalls = reader.GetDecimal(4)
                                    });
                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (e.g., wrong column type)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");
                                    // Optionally skip this record or set defaults
                                    callstotal.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        DataSourceSequence = reader.GetInt32(1),
                                        PBXVendor = reader.GetString(2),
                                        CallDate = DateTime.MinValue, 
                                        TotalCalls = 0
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
               
                throw;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return callstotal;

        }
        // GetCollectionStats

        public async Task<List<CollectionStats>> GetCollectionStatsAsync()
        {
            var collectionStats = new List<CollectionStats>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetCollectionStats", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                await conn.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        collectionStats.Add(new CollectionStats
                        {
                            CustomerID = reader.GetInt32(2),
                            Company = reader.GetString(3),
                            DataSourceName = reader.GetString(4),
                            DataSourceTypeDesc = reader.GetString(5),
                            PBXVendor = reader.GetString(6),
                            MinsSinceCall = reader.GetInt32(7),
                            LastCall = reader.GetDateTime(8),
                            Settings = reader.GetString(9),
                            Settings2 = reader.GetString(10),

                            // FLOAT → GetDouble → cast to float
                            InstalledVersion = (float)reader.GetDouble(11),

                            // INT or DECIMAL → safe conversion
                            InstalledBuild = Convert.ToInt32(reader.GetValue(12))
                        });
                    }
                }
            }

            return collectionStats;
        }


        public async Task<List<CollectionStats>> GetCollectionStatsByCustomerAsync(int? customerId)
        {
            var collectionStats = new List<CollectionStats>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("GetCollectionStatsByCustomer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ⭐ Add parameters (NULL values allowed)
                    cmd.Parameters.AddWithValue("@CustomerID", customerId ?? (object)DBNull.Value);


                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            collectionStats.Add(new CollectionStats
                            {
                                CustomerID = reader.GetInt32(0),
                                Company = reader.GetString(1),
                                DataSourceName = reader.GetString(2),
                                DataSourceTypeDesc = reader.GetString(3),
                                PBXVendor = reader.GetString(4),
                                MinsSinceCall = reader.GetInt32(5),
                                LastCall = reader.GetDateTime(6),
                                Settings = reader.GetString(7),
                                Settings2 = reader.GetString(8),

                                // FLOAT → GetDouble → cast to float
                                InstalledVersion = (float)reader.GetDouble(9),

                                // Build may be INT or DECIMAL → safe conversion
                                InstalledBuild = Convert.ToInt32(reader.GetValue(10))
                            });
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return collectionStats;
        }


        public async Task<List<CollectionStats>> GetCollectionStatsByDateRangeAsync(int? customerId, DateTime? startDate, DateTime? endDate)
        {
            var collectionStatsByDate = new List<CollectionStats>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("GetCollectionStatsNew", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ⭐ Add parameters (NULL values allowed)
                    cmd.Parameters.AddWithValue("@CustomerID", customerId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@StartDate", startDate ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@EndDate", endDate ?? (object)DBNull.Value);




                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            collectionStatsByDate.Add(new CollectionStats
                            {
                                CustomerID = reader.GetInt32(0),
                                Company = reader.GetString(1),
                                DataSourceName = reader.GetString(2),
                                DataSourceTypeDesc = reader.GetString(3),
                                PBXVendor = reader.GetString(4),
                                MinsSinceCall = reader.GetInt32(5),
                                LastCall = reader.GetDateTime(6),
                                Settings = reader.GetString(7),
                                Settings2 = reader.GetString(8),

                                // FLOAT → GetDouble → cast to float
                                InstalledVersion = (float)reader.GetDouble(9),

                                // Build may be INT or DECIMAL → safe conversion
                                InstalledBuild = Convert.ToInt32(reader.GetValue(10))
                            });
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return collectionStatsByDate;
        }


        //GetAllEvents
        public async Task<List<Event>> GetAllEventsAsync()
        {
            var allEvents = new List<Event>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllEvents", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    allEvents.Add(new Event
                                    {
                                        Sequence = reader.GetInt32(0),
                                        Invalid = reader.GetBoolean(1),
                                        ID = reader.GetInt32(2),
                                        Company = reader.GetString(3),
                                        Date_Time = reader.GetDateTime(4)
                                    });
                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (e.g., wrong column type)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");
                                    // Optionally skip this record or set defaults
                                    allEvents.Add(new Event
                                    {
                                        Sequence = Convert.ToInt32(reader.GetDecimal(0)),
                                        Invalid = reader.GetByte(1) != 0,
                                        ID = reader.GetInt32(2),
                                        Company = reader.GetString(3),
                                        Date_Time = reader.GetDateTime(4),
                                        Type = reader.GetString(5),
                                        Operation = reader.GetString(6)
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");

                throw;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return allEvents;
        }

        //GetAllCustomers


        public async Task<List<CustomerCall>> GetAllCustomersAsync()
        {
            var allCustomers = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllCustomers", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    allCustomers.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        CompanyName = reader.GetString(1)

                                    });
                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (e.g., wrong column type)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");
                                    // Optionally skip this record or set defaults
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");

                throw;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return allCustomers;
        }





























        public async Task<List<RecentConnection>> GetMostRecentConnectionAsync()
        {
            var recentConnections = new List<RecentConnection>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMostRecentConnection", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    recentConnections.Add(new RecentConnection
                                    {
                                        Sequence = reader.GetInt32(0),
                                        Invalid = reader.GetBoolean(1),
                                        ID = reader.GetInt32(2),
                                        Company = reader.GetString(3),
                                        Date_Time = reader.GetDateTime(4)
                                    });
                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (e.g., wrong column type)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");
                                    // Optionally skip this record or set defaults
                                    recentConnections.Add(new RecentConnection
                                    {
                                        Sequence = Convert.ToInt32(reader.GetDecimal(0)),
                                        Invalid = reader.GetByte(1) != 0,
                                        ID = reader.GetInt32(2),
                                        Company = reader.GetString(3),
                                        Date_Time = reader.GetDateTime(4)
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");

                throw;
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return recentConnections;
        }



        public async Task<List<CustomerCall>> GetCustomerCallsAsync(int customerId, DateTime startDate, DateTime endDate)
        {
            var calls = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetTotalCustomerCallsByDateRange", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        cmd.Parameters.AddWithValue("@StartCallDate", startDate);
                        cmd.Parameters.AddWithValue("@EndCallDate", endDate);

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    calls.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        CallDate = reader.GetDateTime(1),   // may throw if not a DateTime
                                        TotalCalls = reader.GetDecimal(2)
                                    });
                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (e.g., wrong column type)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");

                                    // Optionally add a fallback record or skip
                                    calls.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        CallDate = DateTime.MinValue, // fallback
                                        TotalCalls = 0
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw; // rethrow or log depending on your needs
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return calls;
        }

        public async Task<List<CustomerCall>> GetCustomerCallCountByDateAsync(int customerId, DateTime callDate)
        {
            var customerCalls = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCustomerCallCountByDate", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        cmd.Parameters.AddWithValue("@CallDate", callDate);

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    customerCalls.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        DataSourceSequence = reader.GetInt32(1),
                                        CallDate = reader.GetDateTime(2),   // may throw if not a DateTime
                                        TotalCalls = reader.GetDecimal(3)
                                    });
                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (wrong column type, etc.)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");

                                    // Optionally add a fallback record or skip
                                    customerCalls.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        DataSourceSequence = reader.GetInt32(1),
                                        CallDate = DateTime.MinValue, // fallback
                                        TotalCalls = 0
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw; // rethrow or log depending on your needs
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return customerCalls;
        }


        public async Task<List<CustomerCall>> GetCustomerCallsWeeklyReportAsync(int customerId)
        {
            var customerWeeklyCalls = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCustomerWeeklyCallsForSixMonths", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var customerIdValue = reader.GetInt32(reader.GetOrdinal("customer_id"));
                                var weekStartValue = reader.GetDateTime(reader.GetOrdinal("week_start"));

                                // SUM(Calls) may be BIGINT or DECIMAL → read as decimal
                                var totalCallsValue = reader.IsDBNull(reader.GetOrdinal("total_calls"))
                                    ? 0
                                    : Convert.ToInt32(reader.GetDecimal(reader.GetOrdinal("total_calls")));

                                customerWeeklyCalls.Add(new CustomerCall
                                {
                                    CustomerId = customerIdValue,
                                    CallDate = weekStartValue,
                                    TotalCalls = totalCallsValue
                                });
                            }

                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw; // rethrow or log depending on your needs
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return customerWeeklyCalls;
        }

        public async Task<List<CustomerCall>> GetMonthlyCallSummaryByCustomerAsync(int customerId)
        {
            var customerMonthlyCalls = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("GetMonthlyCallsByCustomer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Column 0: Customer_ID (int)
                            int custId = reader.GetInt32(0);

                            // Column 1: Month string "yyyy-MM"
                            var monthString = reader.GetString(1); // "2025-12"
                                                                   // Convert "2025-12" → DateTime (2025-12-01)
                            DateTime callDate = DateTime.ParseExact(
                                monthString + "-01",
                                "yyyy-MM-dd",
                                null
                            );


                            // Column 2: Total_Calls (int or decimal depending on SQL)
                            int totalCalls = Convert.ToInt32(reader.GetValue(2));

                            customerMonthlyCalls.Add(new CustomerCall
                            {
                                CustomerId = custId,
                                CallDate = callDate,
                                TotalCalls = totalCalls
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }

            return customerMonthlyCalls;
        }

        public async Task<List<CustomerCall>> GetAlertsForCustomersByPBXVendorAsync(int customerId)
        {
            var customerCalls = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAlertsForCustomersByPBXVendorAndDataSource", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    // Safely read Prev_Month_Calls
                                    int? prevMonthCalls = reader.IsDBNull(reader.GetOrdinal("Prev_Month_Calls"))
                                        ? (int?)null
                                        : Convert.ToInt32(reader.GetDecimal(reader.GetOrdinal("Prev_Month_Calls")));

                                    customerCalls.Add(new CustomerCall
                                    {
                                        MonthDate = reader["Month"].ToString(),
                                        CustomerId = reader.GetInt32(reader.GetOrdinal("Customer_ID")),
                                        PBXVendor = reader["PBX_Vendor"].ToString(),
                                        DataSourceSequence = reader.GetInt32(reader.GetOrdinal("Data_Source_Sequence")),
                                        TotalCalls = reader.GetDecimal(reader.GetOrdinal("Total_Calls")),
                                        PreviousMonthCalls = reader.IsDBNull(reader.GetOrdinal("Prev_Month_Calls"))? (int?)null : Convert.ToInt32(reader.GetDecimal(reader.GetOrdinal("Prev_Month_Calls"))),
                                        Comment = reader["Comment"].ToString()
                                    });

                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (wrong column type, etc.)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");

                                    // Optionally add a fallback record or skip
                                    customerCalls.Add(new CustomerCall
                                    {
                                        MonthDate = string.Empty,
                                        CustomerId = 0,
                                        PBXVendor = string.Empty,
                                        DataSourceSequence = 0,
                                        TotalCalls = 0,
                                        PreviousMonthCalls = null,
                                        Comment = $"Conversion error: {ex.Message}"
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw; // rethrow or log depending on your needs
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return customerCalls;
        }

        //CustomerLinks Report

        public async Task<List<CustomerLink>> GetLinksByCustomerAsync(int customerId)
        {
            var customerLinks = new List<CustomerLink>();
            var connectionString = _configuration.GetConnectionString("CustomerConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("GetAllLinks", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", customerId);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            try
                            {
                                customerLinks.Add(new CustomerLink
                                {
                                    Id = reader.GetInt32(0),
                                    CompanyName = reader.GetString(1),
                                    PublishDateTime = reader.GetDateTime(2),
                                    FTPUserName = reader.GetString(3),
                                    FTPPassword = reader.GetString(4),
                                    FTPDirectory = reader.GetString(5),
                                    FTPFileName = reader.GetString(6),
                                    Description = reader.GetString(7),
                                    URLLink = reader.GetString(8)


                                });
                            }
                            catch (InvalidCastException ex)
                            {
                                // Handle conversion issues (e.g., wrong column type)
                                Console.WriteLine($"Data conversion error: {ex.Message}");
                                // Optionally skip this record or set defaults
                                customerLinks.Add(new CustomerLink
                                {
                                    Id = reader.GetInt32(0),
                                    CompanyName = reader.GetString(1),
                                    PublishDateTime = reader.GetDateTime(2),
                                    FTPUserName = reader.GetString(3),
                                    FTPPassword = reader.GetString(4),
                                    FTPDirectory = reader.GetString(5),
                                    FTPFileName = reader.GetString(6),
                                    Description = reader.GetString(7),
                                    URLLink = reader.GetString(8)

                                });
                            }
                        }

                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }

            return customerLinks;
        }




        //Report Output 


        public async Task<List<ReportOutput>> GetReportOutputByCustomerAsync(int? customerId, DateTime? startDate, DateTime? endDate)
        {
            var reportOutput = new List<ReportOutput>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("GetReportOutputNew", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ⭐ Add parameters (NULL values allowed)
                    cmd.Parameters.AddWithValue("@CustomerID", customerId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@StartDate", startDate ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@EndDate", endDate ?? (object)DBNull.Value);

                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reportOutput.Add(new ReportOutput
                            {
                                Id = reader.GetInt32(0),
                                Company = reader.GetString(1),
                                DateTime = reader.GetDateTime(2),
                                Note = reader.GetString(3),
                                Description = reader.GetString(4),
                                Source = reader.GetString(5),
                                Client = reader.GetString(6),
                                UserComputer = reader.GetString(7),
                                OsUser = reader.GetString(8),
                                Version = reader.IsDBNull(9) ? 0: double.TryParse(reader.GetValue(9).ToString(), out var v) ? v : 0,
                                Build = reader.IsDBNull(10) ? 0  : int.TryParse(reader.GetValue(10).ToString(), out var b) ? b : 0,


                                Expires = reader.GetDateTime(11),
                                OsName = reader.GetString(12),
                                OsVersion = reader.IsDBNull(13)  ? 0: double.TryParse(reader.GetValue(13).ToString(), out var ov) ? ov : 0,
                                OsBuild = reader.IsDBNull(14) ? 0: int.TryParse(reader.GetValue(14).ToString(), out var ob) ? ob : 0,

                                OsServicePack = reader.GetString(15)

                            });
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return reportOutput;
        }



        public async Task<List<CustomerCall>> GetCustomersByExpiryAsync(DateTime startDate, DateTime endDate)
        {
            var customersByExpiry = new List<CustomerCall>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCustomersListForExpiry", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@StartDt", startDate);
                        cmd.Parameters.AddWithValue("@EndDt", endDate);

                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                try
                                {
                                    customersByExpiry.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0),
                                        CompanyName = reader.GetString(1)

                                    });
                                }
                                catch (InvalidCastException ex)
                                {
                                    // Handle conversion issues (e.g., wrong column type)
                                    Console.WriteLine($"Data conversion error: {ex.Message}");

                                    // Optionally add a fallback record or skip
                                    customersByExpiry.Add(new CustomerCall
                                    {
                                        CustomerId = reader.GetInt32(0)
                                      
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL-related errors
                Console.WriteLine($"SQL Error: {sqlEx.Message}");
                throw; // rethrow or log depending on your needs
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                throw;
            }

            return customersByExpiry;
        }


























    }
}




























