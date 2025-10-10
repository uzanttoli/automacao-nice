
namespace PyxisNice.Models
{
    public class Credentials
    {
        public string User { get; set; }
        public string Password { get; set; }
    }

    public class Reports
    {
        public int ActiveAgents { get; set; }
        public int ActiveContacts { get; set; }
        public int AgentTimeCard { get; set; }
        public int IC_Reports_AgentSummary { get; set; }
        public int SkillSummary { get; set; }
        public string SkillSummary_V2 { get; set; }
    }

    public class Account
    {
        public Credentials Credentials { get; set; }
        public Reports Reports { get; set; }
        public int Status { get; set; }
    }

    public class AppSettings
    {
        public List<Account> Accounts { get; set; }
    }

}
