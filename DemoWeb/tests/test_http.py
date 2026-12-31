"""End-to-end HTTP tests with actual API server and a temporary SQLite database."""
import unittest,tempfile,subprocess,sys,os,json,urllib.request,urllib.error,socket,time
from pathlib import Path
BASE=Path(__file__).resolve().parents[1]
class HttpTests(unittest.TestCase):
    def setUp(self):
        self.tmp=tempfile.TemporaryDirectory()
        s=socket.socket();s.bind(('127.0.0.1',0));port=s.getsockname()[1];s.close()
        self.base=f'http://127.0.0.1:{port}'
        self.proc=subprocess.Popen([sys.executable,'app.py'],cwd=BASE,
          env={**os.environ,'CANDIDATES_DEMO_DB':str(Path(self.tmp.name)/'demo.db'),'PORT':str(port),'PYTHONDONTWRITEBYTECODE':'1'},
          stdout=subprocess.PIPE,stderr=subprocess.DEVNULL)
        self.proc.stdout.readline()
    def tearDown(self):
        self.proc.terminate();self.proc.wait(timeout=5);self.proc.stdout.close();self.tmp.cleanup()
    def get(self,path): return urllib.request.urlopen(self.base+path,timeout=5).read()
    def post(self,path,data):
        return json.loads(urllib.request.urlopen(urllib.request.Request(self.base+path,
           json.dumps(data).encode(),{'Content-Type':'application/json'}),timeout=5).read())
    def test_workflow(self):
        self.assertIn(b'Candidates',self.get('/'))
        self.assertEqual(len(json.loads(self.get('/api/data'))['candidates']),5)
        self.assertEqual(set(json.loads(self.get('/api/skills?cv=1'))),{9,10})
        self.assertEqual([x['CVNo'] for x in json.loads(self.get('/api/matches?job=1'))],[0,1])
        csv=self.get('/api/export?job=1').decode('utf-8-sig')
        self.assertIn('Nguyễn Văn A',csv);self.assertIn('Nguyễn Văn B',csv);self.assertNotIn('Nguyễn Văn C',csv)
        self.assertEqual([x['CVNo'] for x in json.loads(self.get('/api/matches?job=2'))],[2])
        update={'cv':1,'name':'Nguyễn Văn B','email':'b@gmail.com','years':'4','salary':'6000','skills':[9,10,12]}
        self.assertTrue(self.post('/api/update',update)['ok'])
        self.assertEqual(set(json.loads(self.get('/api/skills?cv=1'))),{9,10,12})
        update['email']='a@gmail.com'
        with self.assertRaises(urllib.error.HTTPError) as e:self.post('/api/update',update)
        self.assertEqual(e.exception.code,400)
        self.assertTrue(self.post('/api/delete',{'cv':1})['ok'])
        self.assertEqual([x['CVNo'] for x in json.loads(self.get('/api/matches?job=1'))],[0])
