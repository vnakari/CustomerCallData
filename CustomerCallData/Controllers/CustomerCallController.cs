using CustomerCallData.Data;
using CustomerCallData.Models;
using CustomerCallData.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;

namespace CustomerCallData.Controllers
{
   // [Authorize]
    [ApiController]
    [Route("api/[controller]")]

    public class CustomerCallController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CustomercallsService _customercallsService;

        public CustomerCallController(AppDbContext context, CustomercallsService customercallsService)
        {
            _context = context;
            _customercallsService = customercallsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerCallCounts()
        {
            var customercalls = await _customercallsService.GetCustomerCallCountAsync();
            return Ok(customercalls);
        }

        [HttpGet("bycustomer/{customerId}/bystartdate/{startDate}/byenddate/{endDate}")]
        public async Task<IActionResult> GetCustomerCallsAsync(int customerId, DateTime startDate, DateTime endDate)
        {
            var customercalls = await _customercallsService.GetCustomerCallsAsync(customerId, startDate, endDate);
            return Ok(customercalls);
        }


        [HttpGet("bycustomer/{customerId}/bycalldate/{callDate}")]
        public async Task<IActionResult> GetCustomerCallCountByDateAsync(int customerId, DateTime callDate)
        {
            var custCalls = await _customercallsService.GetCustomerCallCountByDateAsync(customerId, callDate);
            return Ok(custCalls);
        }

      //  [Authorize(Roles = "Tech")]

        [HttpGet("bycustomer/{customerId}")]
        public async Task<IActionResult> GetCustomerCallsWeeklyReportAsync(int customerId)
        {
            var custCalls = await _customercallsService.GetCustomerCallsWeeklyReportAsync(customerId);
            return Ok(custCalls);
        }
      //  [Authorize(Roles = "Tech")]

        [HttpGet("monthlysummary/{customerId}")]
        public async Task<IActionResult> GetMonthlyCallSummaryByCustomerAsync(int customerId)
        {
            var custCalls = await _customercallsService.GetMonthlyCallSummaryByCustomerAsync(customerId);
            return Ok(custCalls);
        }


        [HttpGet("alerts/{customerId}")]
        public async Task<IActionResult> GetAlertsForCustomersByPBXVendorAsync(int customerId)
        {
            var custCalls = await _customercallsService.GetAlertsForCustomersByPBXVendorAsync(customerId);
            return Ok(custCalls);
        }

        [HttpGet("recentconnection")]
        public async Task<IActionResult> GetMostRecentConnectionAsync()
        {
            var recentConnection = await _customercallsService.GetMostRecentConnectionAsync();
            return Ok(recentConnection);
        }

        [HttpGet("events")]
        public async Task<IActionResult> GetAllEventsAsync()
        {
            var allEvents = await _customercallsService.GetAllEventsAsync();
            return Ok(allEvents);
        }


        [HttpGet("customers")]
        public async Task<IActionResult> GetAllCustomersAsync()
        {
            var allCustomers = await _customercallsService.GetAllCustomersAsync();
            return Ok(allCustomers);
        }


        //  [Authorize(Roles = "Manager,Tech")]
        [HttpGet("collectionstats")]
        public async Task<IActionResult> GetCollectionStatsAsync()
        {
            var collectionStats = await _customercallsService.GetCollectionStatsAsync();
            return Ok(collectionStats);
        }

        [HttpGet("collectionstatsbycustomer")]
        public async Task<IActionResult> GetCollectionStatsByCustomerAsync( int? customerId)
        {
            var collectionStatsCust = await _customercallsService.GetCollectionStatsByCustomerAsync(
                customerId
            );

            return Ok(collectionStatsCust);
        }

        [HttpGet("collectionstatsbydaterange")]
        public async Task<IActionResult> GetCollectionStatsByDateRangeAsync(int? customerId, DateTime? startDate, DateTime? endDate)
        {
            var collectionStatsByDate = await _customercallsService.GetCollectionStatsByDateRangeAsync(
                customerId, startDate, endDate
            );

            return Ok(collectionStatsByDate);
        }


        //[HttpGet("customersbyexpirydate")]
        //public async Task<IActionResult> GetCustomersByExpiryAsync(DateTime startDate, DateTime endDate)
        //{
        //    var customersListByExpiry = await _customercallsService.GetCustomersByExpiryAsync(
        //        startDate, endDate
        //    );

        //    return Ok(customersListByExpiry);
        //}

        [HttpGet("customersbyexpirydate")]
        public async Task<IActionResult> GetCustomersByExpiryAsync(
    [FromQuery(Name = "start")] DateTime startDate,
    [FromQuery(Name = "end")] DateTime endDate)
        {
            var customersListByExpiry = await _customercallsService.GetCustomersByExpiryAsync(startDate, endDate);
            return Ok(customersListByExpiry);
        }



        [HttpGet("reportoutputbycustomer")]
        public async Task<IActionResult> GetReportOutputByCustomerAsync(int? customerId, DateTime? startDate, DateTime? endDate)
        {
            var reportOutput = await _customercallsService.GetReportOutputByCustomerAsync(
                customerId, startDate, endDate
            );

            return Ok(reportOutput);
        }

        [HttpGet("getlinks/{customerId}")]
        public async Task<IActionResult> GetLinksByCustomerAsync(int customerId)
        {
            var custCalls = await _customercallsService.GetLinksByCustomerAsync(customerId);
            return Ok(custCalls);
        }



    }
}
