using System.Collections.Generic;

namespace Candidate.DAL
{
    public sealed class CandidateInfo
    {
        public int CVNo { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public int? WorkExperienceYear { get; set; }
        public decimal? ExpectedSalary { get; set; }
    }

    public sealed class Skill
    {
        public int SkillNo { get; set; }
        public string SkillName { get; set; }
        public override string ToString() { return SkillName; }
    }

    public sealed class Job
    {
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string JobDescription { get; set; }
        public int RequiredSkillId { get; set; }
        public string SkillName { get; set; }
        public int RequiredExperience { get; set; }
        public decimal RequiredMaxSalary { get; set; }
        public override string ToString() { return JobTitle; }
    }

    public interface ICandidateRepository
    {
        List<CandidateInfo> GetCandidates();
        List<Skill> GetSkills();
        List<int> GetCandidateSkills(int cvNo);
        List<Job> GetJobs();
        List<CandidateInfo> FindMatches(int jobId);
        void Update(CandidateInfo candidate, IEnumerable<int> skills);
        void Delete(int cvNo);
    }
}
