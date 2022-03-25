using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IBookingRepository
    {
        Task<string> SaveWorkOrderBooking(WorkOrderBookingParam Param);
        Task<IEnumerable<WorkOrderBookingModel>> GetWorkBookings(BookingSearchParam parm);
        Task<WorkOrderBookingModel> GetWorkBookingsByID(WorkBookingIDParam parm);
    }
}
