using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Candidate.DAL
{
    public sealed class CandidateRepository : ICandidateRepository
    {
        private readonly string connectionString;
        public CandidateRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) throw new ArgumentException("Thiếu chuỗi kết nối.");
            this.connectionString = connectionString;
        }

        private SqlConnection Open()
        {
            var connection = new SqlConnection(connectionString);
            try { connection.Open(); return connection; }
            catch { connection.Dispose(); throw; }
        }

        private static CandidateInfo ReadCandidate(SqlDataReader r)
        {
            return new CandidateInfo {
                CVNo = r.GetInt32(0), FullName = r.GetString(1), EmailAddress = r.GetString(2),
                WorkExperienceYear = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                ExpectedSalary = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4)
            };
        }

        private const string Fields = "c.CVNo,c.FullName,c.EmailAddress,c.WorkExperienceYear,c.ExpectedSalary";
        private List<CandidateInfo> ReadCandidates(string sql, int? job)
        {
            var result = new List<CandidateInfo>();
            using (var cn = Open())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (job.HasValue) cmd.Parameters.Add("@jobId", SqlDbType.Int).Value = job.Value;
                using (var r = cmd.ExecuteReader()) while (r.Read()) result.Add(ReadCandidate(r));
            }
            return result;
        }

        public List<CandidateInfo> GetCandidates()
        {
            return ReadCandidates("SELECT " + Fields + " FROM dbo.Candidate c ORDER BY c.CVNo", null);
        }

        public List<Skill> GetSkills()
        {
            var result = new List<Skill>();
            using (var cn = Open())
            using (var cmd = new SqlCommand("SELECT SkillNo,SkillName FROM dbo.Skill ORDER BY SkillName", cn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) result.Add(new Skill { SkillNo = r.GetInt32(0), SkillName = r.GetString(1) });
            return result;
        }

        public List<int> GetCandidateSkills(int cvNo)
        {
            var result = new List<int>();
            using (var cn = Open())
            using (var cmd = new SqlCommand("SELECT SkillNo FROM dbo.CandidateSkill WHERE CVNo=@cv", cn))
            {
                cmd.Parameters.Add("@cv", SqlDbType.Int).Value = cvNo;
                using (var r = cmd.ExecuteReader()) while (r.Read()) result.Add(r.GetInt32(0));
            }
            return result;
        }

        public List<Job> GetJobs()
        {
            var result = new List<Job>();
            const string sql = @"SELECT j.JobId,j.JobTitle,j.JobDescription,j.RequiredSkillId,s.SkillName,
                j.RequiredExperience,j.RequiredMaxSalary FROM dbo.Job j INNER JOIN dbo.Skill s
                ON s.SkillNo=j.RequiredSkillId ORDER BY j.JobId";
            using (var cn = Open())
            using (var cmd = new SqlCommand(sql, cn))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) result.Add(new Job { JobId=r.GetInt32(0), JobTitle=r.GetString(1),
                    JobDescription=r.IsDBNull(2) ? "" : r.GetString(2), RequiredSkillId=r.GetInt32(3),
                    SkillName=r.GetString(4), RequiredExperience=r.GetInt32(5), RequiredMaxSalary=r.GetDecimal(6) });
            return result;
        }

        public List<CandidateInfo> FindMatches(int jobId)
        {
            const string condition = @" FROM dbo.Candidate c CROSS JOIN dbo.Job j
                WHERE j.JobId=@jobId AND c.WorkExperienceYear>=j.RequiredExperience
                AND c.ExpectedSalary<=j.RequiredMaxSalary AND EXISTS
                (SELECT 1 FROM dbo.CandidateSkill cs WHERE cs.CVNo=c.CVNo AND cs.SkillNo=j.RequiredSkillId)
                ORDER BY c.CVNo";
            return ReadCandidates("SELECT " + Fields + condition, jobId);
        }

        public void Update(CandidateInfo candidate, IEnumerable<int> skills)
        {
            using (var cn = Open())
            using (var tx = cn.BeginTransaction())
            {
                try {
                    const string sql = @"UPDATE dbo.Candidate SET FullName=@name,EmailAddress=@email,
                        WorkExperienceYear=@years,ExpectedSalary=@salary WHERE CVNo=@cv";
                    using (var cmd = new SqlCommand(sql, cn, tx)) {
                        cmd.Parameters.Add("@cv", SqlDbType.Int).Value=candidate.CVNo;
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar,100).Value=candidate.FullName;
                        cmd.Parameters.Add("@email", SqlDbType.NVarChar,100).Value=candidate.EmailAddress;
                        cmd.Parameters.Add("@years", SqlDbType.Int).Value=(object)candidate.WorkExperienceYear ?? DBNull.Value;
                        var salary=cmd.Parameters.Add("@salary", SqlDbType.Decimal); salary.Precision=18; salary.Scale=2;
                        salary.Value=(object)candidate.ExpectedSalary ?? DBNull.Value;
                        if(cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("Ứng viên không còn tồn tại.");
                    }
                    using (var cmd = new SqlCommand("DELETE FROM dbo.CandidateSkill WHERE CVNo=@cv",cn,tx)) {
                        cmd.Parameters.Add("@cv",SqlDbType.Int).Value=candidate.CVNo; cmd.ExecuteNonQuery();
                    }
                    foreach(int skill in skills.Distinct()) using (var cmd = new SqlCommand(
                        "INSERT dbo.CandidateSkill(CVNo,SkillNo) VALUES(@cv,@skill)",cn,tx)) {
                        cmd.Parameters.Add("@cv",SqlDbType.Int).Value=candidate.CVNo;
                        cmd.Parameters.Add("@skill",SqlDbType.Int).Value=skill; cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                } catch { tx.Rollback(); throw; }
            }
        }

        public void Delete(int cvNo)
        {
            // FK CandidateSkill -> Candidate sử dụng ON DELETE CASCADE.
            using (var cn=Open())
            using (var cmd=new SqlCommand("DELETE FROM dbo.Candidate WHERE CVNo=@cv",cn)) {
                cmd.Parameters.Add("@cv",SqlDbType.Int).Value=cvNo;
                if(cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException("Ứng viên không còn tồn tại.");
            }
        }
    }
}
