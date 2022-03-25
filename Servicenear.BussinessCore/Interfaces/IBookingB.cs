using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
  public  interface IBookingB
    {
        Task<string> SaveWorkOrderBooking(WorkOrderBookingParam parms);
        Task<IEnumerable<WorkOrderBookingModel>> GetWorkBookings(BookingSearchParam parms);
        Task<WorkOrderBookingModel> GetWorkBookingsByID(WorkBookingIDParam parms);
    }
}
