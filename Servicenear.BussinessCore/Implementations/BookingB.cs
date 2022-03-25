using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
   public class BookingB : IBookingB
    {
        readonly IBookingRepository _bookingRepo;




        public BookingB(IBookingRepository bookingRepository)
        {
            _bookingRepo = bookingRepository;

        }

        public Task<string> SaveWorkOrderBooking(WorkOrderBookingParam parms)
        {

            return _bookingRepo.SaveWorkOrderBooking(parms);
        }
        public Task<IEnumerable<WorkOrderBookingModel>> GetWorkBookings(BookingSearchParam parms)
        {

            return _bookingRepo.GetWorkBookings(parms);
        }
        public Task<WorkOrderBookingModel> GetWorkBookingsByID(WorkBookingIDParam parms)
        {

            return _bookingRepo.GetWorkBookingsByID(parms);
        }
    }
}
