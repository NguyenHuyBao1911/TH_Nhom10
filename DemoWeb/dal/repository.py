"""DAL: SQLite adapter for the portable demonstration, mirroring the four SQL Server tables."""
import sqlite3
from pathlib import Path

SCHEMA = """
PRAGMA foreign_keys=ON;
CREATE TABLE IF NOT EXISTS Candidate(CVNo INTEGER PRIMARY KEY,FullName TEXT NOT NULL,
 EmailAddress TEXT NOT NULL COLLATE NOCASE UNIQUE,WorkExperienceYear INTEGER,ExpectedSalary NUMERIC);
CREATE TABLE IF NOT EXISTS Skill(SkillNo INTEGER PRIMARY KEY,SkillName TEXT NOT NULL UNIQUE);
CREATE TABLE IF NOT EXISTS CandidateSkill(CVNo INTEGER NOT NULL REFERENCES Candidate ON DELETE CASCADE,
 SkillNo INTEGER NOT NULL REFERENCES Skill ON DELETE CASCADE,PRIMARY KEY(CVNo,SkillNo));
CREATE TABLE IF NOT EXISTS Job(JobId INTEGER PRIMARY KEY,JobTitle TEXT NOT NULL,JobDescription TEXT,
 RequiredSkillId INTEGER NOT NULL REFERENCES Skill,RequiredExperience INTEGER NOT NULL,RequiredMaxSalary NUMERIC NOT NULL);
CREATE TABLE IF NOT EXISTS SeedInfo(Initialized INTEGER PRIMARY KEY);
"""
CANDIDATES=[(0,'Nguyễn Văn A','a@gmail.com',2,5000),(1,'Nguyễn Văn B','b@gmail.com',3,6000),
 (2,'Nguyễn Văn C','c@gmail.com',5,6000),(3,'Nguyễn Văn D','d@gmail.com',4,3000),(4,'Nguyễn Văn E','e@gmail.com',None,None)]
SKILLS=[(14,'AI'),(17,'Android app development (Kotlin)'),(9,'C#'),(15,'Data Analysis'),(13,'HTML, CSS, Javascript'),
 (16,'iOS app development (Swift)'),(10,'Java'),(12,'Python'),(11,'Spring Boot (Java)')]
LINKS=[(0,9),(0,11),(1,9),(1,10),(2,12),(2,13),(3,10),(3,11),(4,10),(4,12),(4,13)]
JOBS=[(1,'Senior Full Stack Developer C#','Lập trình C#',9,1,7000),(2,'Chuyên viên lập trình Web','Phát triển giao diện web',13,2,7000),
 (3,'Python Developer','Phát triển ứng dụng Python',12,3,6500)]

class Repository:
    def __init__(self, path):
        self.path=Path(path)
        with self.connect() as db:
            db.executescript(SCHEMA)
            if not db.execute("SELECT 1 FROM SeedInfo").fetchone():
                db.executemany("INSERT INTO Candidate VALUES (?,?,?,?,?)",CANDIDATES)
                db.executemany("INSERT INTO Skill VALUES (?,?)",SKILLS)
                db.executemany("INSERT INTO CandidateSkill VALUES (?,?)",LINKS)
                db.executemany("INSERT INTO Job VALUES (?,?,?,?,?,?)",JOBS)
                db.execute("INSERT INTO SeedInfo VALUES (1)")
    def connect(self):
        db=sqlite3.connect(self.path)
        db.row_factory=sqlite3.Row
        db.execute("PRAGMA foreign_keys=ON")
        return db
    def query(self,sql,args=()):
        with self.connect() as db:
            return [dict(r) for r in db.execute(sql,args)]
    def candidates(self):
        return self.query("SELECT * FROM Candidate ORDER BY CVNo")
    def skills(self):
        return self.query("SELECT * FROM Skill ORDER BY SkillName")
    def candidate_skills(self,cv):
        return [r['SkillNo'] for r in self.query("SELECT SkillNo FROM CandidateSkill WHERE CVNo=?",(cv,))]
    def jobs(self):
        return self.query("SELECT j.*,s.SkillName FROM Job j JOIN Skill s ON j.RequiredSkillId=s.SkillNo ORDER BY JobId")
    def matches(self,job):
        return self.query("""SELECT c.* FROM Candidate c CROSS JOIN Job j WHERE j.JobId=?
            AND c.WorkExperienceYear>=j.RequiredExperience AND c.ExpectedSalary<=j.RequiredMaxSalary
            AND EXISTS(SELECT 1 FROM CandidateSkill cs WHERE cs.CVNo=c.CVNo AND cs.SkillNo=j.RequiredSkillId)
            ORDER BY c.CVNo""",(job,))
    def update(self,cv,full_name,email,years,salary,skills):
        with self.connect() as db:
            if db.execute("UPDATE Candidate SET FullName=?,EmailAddress=?,WorkExperienceYear=?,ExpectedSalary=? WHERE CVNo=?",
                          (full_name,email,years,salary,cv)).rowcount !=1:
                raise ValueError("Hồ sơ không còn tồn tại.")
            db.execute("DELETE FROM CandidateSkill WHERE CVNo=?",(cv,))
            db.executemany("INSERT INTO CandidateSkill VALUES (?,?)",[(cv,s) for s in set(skills)])
    def delete(self,cv):
        with self.connect() as db:
            if db.execute("DELETE FROM Candidate WHERE CVNo=?",(cv,)).rowcount!=1:
                raise ValueError("Hồ sơ không còn tồn tại.")
