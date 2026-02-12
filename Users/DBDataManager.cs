using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users;
using Microsoft.EntityFrameworkCore;

namespace User
{
    // tas pats, kas FigureXMLDataManager, bet darbam ar DB
    public class DBDataManager : IDataManager
    {
        public ObjectAddManager oam { get; set; }   // objektu pārvaldnieks
        public UserContext uc { get; set; }         // DB konteksts

        public DBDataManager()  // konstruktors, kas inicializē UserContext un ObjectAddManager
        {
            uc = new UserContext();
            oam = new ObjectAddManager(uc);
        }

        public void createTestData()    // izveido testa datus
        {
            var employee = new Employee
            {
                UserID = 1,
                UserName = "Māris Priede",
                Email = "priedemaris5@gmail.com",
                IsActive = true,
                ContractDate = new DateTime(2020, 5, 1)
            };
            uc.Employees.Add(employee);

            var danielsEmployee = new Employee
            {
                UserID = 2,
                UserName = "Daniels Briedis",
                Email = "burunduks234@gmail.com",
                IsActive = true,
                ContractDate = DateTime.Today
            };
            uc.Employees.Add(danielsEmployee);

            var itSupport = new ITSupport(danielsEmployee, SpecializationType.Network);
            uc.ITSupports.Add(itSupport);

            uc.ITSupports.Add(new ITSupport("Zane", "zanegraav@gmail.com", 3, true, SpecializationType.Network));

            var ticket = new Ticket
            {
                Title = "Nevar savienoties ar VPN",
                Description = "Lietotājs nevar savienoties ar kompānijas VPN no mājām",
                Priority = 2,
                CreatedBy = employee,
                Status = TicketStatus.Open,
                IsResolved = false
            };
            uc.Tickets.Add(ticket);

            uc.Assignements.Add(new Assignement
            {
                AssignedAt = DateTime.Now,
                Support = itSupport,
                Ticket = ticket,
                Comment = "Sākotnējais pienākums — tīkla speciālists."
            });

            oam.Save();
        }

        public string Print()   // drukāšanas metode
        {
            var result = new StringBuilder();

            result.AppendLine("=== EMPLOYEES ===");
            foreach (var e in uc.Employees)
                result.AppendLine($"Name: {e.UserName}, Email: {e.Email}, Active: {e.IsActive}, Contract: {e.ContractDate:d}");

            result.AppendLine("=== SUPPORTS ===");
            foreach (var s in uc.ITSupports)
                result.AppendLine($"{s.UserName}, Email: {s.Email}, Active: {s.IsActive}, Specialization: {s.Specialization}");

            result.AppendLine("=== TICKETS ===");
            foreach (var t in uc.Tickets)
                result.AppendLine($"{t.Title}, Priority: {t.Priority}, Status: {t.Status}, Created by: {t.CreatedBy?.UserName}, Resolved: {t.IsResolved}");

            result.AppendLine("=== ASSIGNMENTS ===");
            foreach (var a in uc.Assignements)
                result.AppendLine($"Assigned to: {a.Support?.UserName}; {a.Ticket?.Title}; Assigned at: {a.AssignedAt:g}, Comment: {a.Comment}");

            return result.ToString();
        }

        public void Load(string path)   // ielāde no DB
        {
            _ = path;
            try
            {
                return;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public void Save(string path)   // saglabāšana DB
        {
            _ = path; // lai izvairītos no brīdinājuma par neizmantotu mainīgo
            try
            {
                uc.SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public void reset()     // izdzēš visus datus no DB
        {
            try
            {
                uc.Employees.RemoveRange(uc.Employees);
                uc.ITSupports.RemoveRange(uc.ITSupports);
                uc.Tickets.RemoveRange(uc.Tickets);
                uc.Assignements.RemoveRange(uc.Assignements);

                uc.SaveChanges();
                oam.objList.Clear();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);

            }
        }
    }
}
