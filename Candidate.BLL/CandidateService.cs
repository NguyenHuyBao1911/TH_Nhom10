using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Candidate.DAL;

namespace Candidate.BLL
{
    public sealed class CandidateService
    {
        private readonly ICandidateRepository repository;
        public CandidateService(ICandidateRepository repository) { this.repository=repository; }
        public List<CandidateInfo> GetCandidates() { return repository.GetCandidates(); }
        public List<Skill> GetSkills() { return repository.GetSkills(); }
        public List<int> GetCandidateSkills(int cvNo) { return repository.GetCandidateSkills(cvNo); }
        public List<Job> GetJobs() { return repository.GetJobs(); }
        public List<CandidateInfo> FindMatches(int jobId) { return repository.FindMatches(jobId); }

        public void Update(CandidateInfo c, IEnumerable<int> skills)
        {
            c.FullName=(c.FullName ?? "").Trim();
            c.EmailAddress=(c.EmailAddress ?? "").Trim();
            if(c.FullName.Length==0 || c.FullName.Length>100) throw new ArgumentException("Họ tên phải có từ 1 đến 100 ký tự.");
            if(c.EmailAddress.Length==0 || c.EmailAddress.Length>100) throw new ArgumentException("Email phải có từ 1 đến 100 ký tự.");
            try {
                var mail=new MailAddress(c.EmailAddress);
                if(mail.Address!=c.EmailAddress || !mail.Host.Contains(".")) throw new FormatException();
            } catch(FormatException) { throw new ArgumentException("Email không hợp lệ."); }
            if(c.WorkExperienceYear.HasValue && c.WorkExperienceYear.Value<0) throw new ArgumentException("Kinh nghiệm không được âm.");
            if(c.ExpectedSalary.HasValue && (c.ExpectedSalary.Value<0 || c.ExpectedSalary.Value>9999999999999999.99m || decimal.Round(c.ExpectedSalary.Value,2)!=c.ExpectedSalary.Value))
                throw new ArgumentException("Mức lương không âm, tối đa 16 chữ số nguyên và 2 chữ số thập phân.");
            var ids=skills.Distinct().ToList();
            if(ids.Except(repository.GetSkills().Select(x=>x.SkillNo)).Any()) throw new ArgumentException("Kỹ năng không hợp lệ.");
            if(repository.GetCandidates().Any(x=>x.CVNo!=c.CVNo && string.Equals(x.EmailAddress,c.EmailAddress,StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Email đã tồn tại.");
            repository.Update(c,ids);
        }
        public void Delete(int cvNo) { repository.Delete(cvNo); }
    }
}
