using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace APPPPPP
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = null;

        public string LastName { get; set; } = null;

        public string Patronimic { get; set; }

        public string Email { get; set; }

        public int UserRoleId { get; set; }

        public string PhoneNumber { get; set; }

        public string ContactData { get; set; }
        public string Login {  get; set; }
        public string Password { get; set; }

    }

    public partial class VendingMachine
    {
        public int Id { get; set; }

        public string SerialNumber { get; set; } = null;

        public string InventoryNumber { get; set; } = null;

        public int ManufacturCompanyId { get; set; }

        public DateTime DateOfComposity { get; set; }

        public DateTime DateOfCommision { get; set; }

        public int OperatindTime { get; set; }

        public int StatusId { get; set; }

        public int CountryId { get; set; }

        public string Location { get; set; }

        public int MachineTypeId { get; set; }

        public decimal? TotalProfit { get; set; }

        public int ModelId { get; set; }


    }

    public class UserRole
    {
        public int Id { get; set; }
        public string Role { get; set; } = null;

    }

}
