"""Run with Python 3.10+: python app.py. No third-party packages."""
from http.server import ThreadingHTTPServer, BaseHTTPRequestHandler
from urllib.parse import urlparse,parse_qs
from pathlib import Path
import json,csv,io,os
from dal.repository import Repository
from bll.service import Service
BASE=Path(__file__).resolve().parent
service=Service(Repository(os.getenv("CANDIDATES_DEMO_DB",str(BASE/"candidates_demo.sqlite3"))))

class Handler(BaseHTTPRequestHandler):
    def send(self,data,status=200,kind="application/json; charset=utf-8"):
        if not isinstance(data,bytes): data=json.dumps(data,ensure_ascii=False).encode()
        self.send_response(status);self.send_header("Content-Type",kind);self.send_header("Content-Length",str(len(data)));self.end_headers();self.wfile.write(data)
    def do_GET(self):
        u=urlparse(self.path);q=parse_qs(u.query)
        try:
            if u.path=="/":
                self.send((BASE/"presentation/index.html").read_bytes(),kind="text/html; charset=utf-8")
            elif u.path=="/api/data": self.send({"candidates":service.candidates(),"skills":service.skills(),"jobs":service.jobs()})
            elif u.path=="/api/skills": self.send(service.candidate_skills(int(q['cv'][0])))
            elif u.path=="/api/matches": self.send(service.matches(int(q['job'][0])))
            elif u.path=="/api/export":
                buf=io.StringIO();w=csv.writer(buf);keys=['CVNo','FullName','EmailAddress','WorkExperienceYear','ExpectedSalary'];w.writerow(keys)
                for row in service.matches(int(q['job'][0])):
                    w.writerow([("'"+v if isinstance(v,str) and v and v[:1] in '=+-@\t\r' else v) for v in [row[k] for k in keys]])
                data=buf.getvalue().encode('utf-8-sig');self.send_response(200);self.send_header('Content-Type','text/csv; charset=utf-8');self.send_header('Content-Disposition','attachment; filename="UngVienPhuHop.csv"');self.send_header("Content-Length",str(len(data)));self.end_headers();self.wfile.write(data)
            else: self.send({"error":"Không tìm thấy"},404)
        except (KeyError,ValueError) as e: self.send({"error":str(e)},400)
    def do_POST(self):
        try:
            data=json.loads(self.rfile.read(int(self.headers['Content-Length'])))
            if self.path=="/api/update":
                service.update(int(data['cv']),data['name'],data['email'],data['years'],data['salary'],[int(s) for s in data['skills']])
            elif self.path=="/api/delete": service.delete(int(data['cv']))
            else: return self.send({"error":"Không tìm thấy"},404)
            self.send({"ok":True})
        except Exception as e: self.send({"error":str(e)},400)

if __name__=="__main__":
    server=ThreadingHTTPServer(("127.0.0.1",int(os.getenv("PORT",8765))),Handler)
    print("Mở http://127.0.0.1:"+str(server.server_port),flush=True)
    server.serve_forever()
