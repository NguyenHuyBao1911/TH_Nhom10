import unittest,tempfile,sys,sqlite3
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from dal.repository import Repository
from bll.service import Service

class CandidateTests(unittest.TestCase):
    def setUp(self):
        self.tmp=tempfile.TemporaryDirectory()
        self.repo=Repository(Path(self.tmp.name)/'test.db')
        self.s=Service(self.repo)
    def tearDown(self): self.tmp.cleanup()
    def ids(self,job): return [c['CVNo'] for c in self.s.matches(job)]
    def test_seed(self):
        self.assertEqual(len(self.s.candidates()),5)
        self.assertEqual(len(self.s.skills()),9)
        self.assertEqual(set(self.s.candidate_skills(1)),{9,10})
    def test_matches(self):
        self.assertEqual(self.ids(1),[0,1])
        self.assertEqual(self.ids(2),[2])
        self.assertEqual(self.ids(3),[2])
    def test_boundary(self):
        self.s.update(0,'Nguyễn Văn A','a@gmail.com','1','7000',[9])
        self.assertIn(0,self.ids(1))
        self.s.update(0,'Nguyễn Văn A','a@gmail.com','0','7000',[9])
        self.assertNotIn(0,self.ids(1))
        self.s.update(0,'Nguyễn Văn A','a@gmail.com','1','7000.01',[9])
        self.assertNotIn(0,self.ids(1))
    def test_update_skills(self):
        self.s.update(1,'Nguyễn Văn B','b@gmail.com','3','6000',[12,12])
        self.assertEqual(self.s.candidate_skills(1),[12])
        self.assertNotIn(1,self.ids(1))
        self.assertIn(1,self.ids(3))
    def test_null(self):
        self.assertNotIn(4,self.ids(2))
        self.s.update(1,'Nguyễn Văn B','b@gmail.com','','',[9])
        self.assertNotIn(1,self.ids(1))
    def test_invalid(self):
        for years,salary in [('-1','0'),('1','-5'),('1','3.1415'),('1.5','0')]:
            with self.assertRaises(ValueError): self.s.update(1,'B','b@gmail.com',years,salary,[9])
        with self.assertRaises(ValueError): self.s.update(1,'B','invalid','1','0',[9])
        with self.assertRaises(ValueError): self.s.update(1,'B','a@gmail.com','1','0',[9])
        with self.assertRaises(ValueError): self.s.update(1,'B','b@gmail.com','1','0',[999])
    def test_delete_cascade(self):
        self.s.delete(1)
        self.assertEqual(self.s.candidate_skills(1),[])
        self.assertEqual(self.ids(1),[0])
    def test_transaction_rollback(self):
        with self.assertRaises(sqlite3.IntegrityError):
            self.repo.update(1,'Not saved','b@gmail.com',4,100,[999])
        self.assertEqual(self.s.candidates()[1]['FullName'],'Nguyễn Văn B')
        self.assertEqual(set(self.s.candidate_skills(1)),{9,10})

if __name__=='__main__': unittest.main(verbosity=2)
