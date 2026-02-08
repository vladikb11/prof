using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace WpfApp1
{
    internal class ApiClient
    {
        string BaseUrl = "http://localhost:5185/api/";
        HttpClient _client = new HttpClient();
        public async Task<bool> loginz(string login, string password)
        {
            var employee = await GetEmployee();
            var eployees = employee?.FirstOrDefault(e => e.Login == login && e.Password == password);
            if (eployees != null)
            {
                Modell1.UserSession.Id = eployees.Id;
                Modell1.UserSession.Name = eployees.Name;
                Modell1.UserSession.Patronimic = eployees.Patronimic;
                Modell1.UserSession.LastName = eployees.LastName;
                Modell1.UserSession.UserRoleId = eployees.UserRoleId;
                Modell1.UserSession.Email = eployees.Email;
                return true;
            }
            return false;
        }

        public async Task<List<Modell1.User>> GetEmployee()
        {
            var respones = await _client.GetAsync($"{BaseUrl}User");
            if (respones.IsSuccessStatusCode)
            {
                var json = await respones.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Modell1.User>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});
            }
            return new List<Modell1.User>();
        }


        public async Task<bool> GetRoleNameForId()
        {
            int id = Modell1.UserSession.UserRoleId;
            var Role = await getRole();
            var RoleName = Role?.FirstOrDefault(r => r.Id == id);
            if (RoleName != null) { Modell1.UserSession.RoleName = RoleName.Role.ToString(); return true; } return false;    
        }

        public async Task<List<Modell1.UserRole>> getRole()
        {
            var Respones = await _client.GetAsync($"{BaseUrl}UserRole");
            if (Respones.IsSuccessStatusCode)
            {
                var json = await Respones.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Modell1.UserRole>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            return new List<Modell1.UserRole>();
        }
        public async Task<List<Models>> getmodels()
        {
            var respones = await _client.GetAsync($"{BaseUrl}/models");
            if (respones.IsSuccessStatusCode) { var json = await respones.Content.ReadAsStringAsync(); return JsonSerializer.Deserialize<List<Models>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); }
            return new List<Models>();
        }

    }

}
