using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace APPPPPP
{
    internal class ApiClient
    {
        string BaseUrl = "http://localhost:5185/api";
        HttpClient _client = new HttpClient();
        public async Task<List<User>> GetEmployee()
        {
            try
            {
                var respones = await _client.GetAsync($"{BaseUrl}/User");
                if (respones.IsSuccessStatusCode)
                {
                    var json = await respones.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<User>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                return new List<User>();
            }
            catch (Exception ex) { MessageBox.Show($"ошибка получения сотрубников: {ex}"); return new List<User>(); }
        }

        public async Task<List<VendingMachine>> GetMachines()
        {
            try
            {
                var respones = await _client.GetAsync($"{BaseUrl}/Machines");

                if (respones.IsSuccessStatusCode)
                {
                    var json = await respones.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<VendingMachine>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                return new List<VendingMachine>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка получения ТА: {ex}");
                return new List<VendingMachine>();

            }
        }

        public async Task<List<UserRole>> GetRole()
        {
            try
            {
                var respones = await _client.GetAsync($"{BaseUrl}/UserRole");
                if (respones.IsSuccessStatusCode)
                {
                    var json = await respones.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<UserRole>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                return new List<UserRole>();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"проблема при получении подробной информации:{ex}");
                return new List<UserRole>();
            }
        }

        public async Task<bool> GetRoleOnID()
        {
            var a = await GetRole();
            var b = a?.FirstOrDefault(u => u.Id == UserSession.RoleID);
            if (b != null) { UserSession.RoleName = b.Role; return true; }
            return false;
        }
        public async Task<bool> GetLogin(string login, string password)
        {
            try
            {
                var employees = await GetEmployee();
                var employee = employees?.FirstOrDefault(e => e.Login == login && e.Password == password);
                if (employee != null)
                {
                    UserSession.Id = employee.Id;
                    UserSession.Name = employee.Name;
                    UserSession.Email = employee.Email;
                    UserSession.LastName = employee.LastName;
                    UserSession.Patronimic = employee.Patronimic;
                    UserSession.PhoneNumber = employee.PhoneNumber;
                    UserSession.ContactData = employee.ContactData;
                    UserSession.RoleID = employee.UserRoleId;
                    return true;
                }
                return false;
            }
            catch (Exception ex) { MessageBox.Show($"ошибка:{ex}"); return false; }
        }



    }

    public class UserSession
    {
        public static int Id { get; set; }
        public static string Name { get; set; }
        public static string Email { get; set; } = "";
        public static string Password { get; set; }
        public static string LastName { get; set; }
        public static string Patronimic { get; set; } = "";
        public static string PhoneNumber { get; set; } = "";
        public static string ContactData { get; set; } = "";
        public static int RoleID { get; set; }
        public static string RoleName { get; set; }
    }
}
