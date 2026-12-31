"""BLL: validation and management operations."""
from decimal import Decimal, InvalidOperation
import re
class Service:
    def __init__(self, repository): self.repo=repository
    def candidates(self): return self.repo.candidates()
    def skills(self): return self.repo.skills()
    def candidate_skills(self,cv): return self.repo.candidate_skills(cv)
    def jobs(self): return self.repo.jobs()
    def matches(self,job): return self.repo.matches(job)
    def delete(self,cv): self.repo.delete(cv)
    def update(self,cv,name,email,years,salary,skills):
        name,email=name.strip(),email.strip()
        if not 1<=len(name)<=100: raise ValueError("Họ tên phải có từ 1 đến 100 ký tự.")
        if len(email)>100 or not re.fullmatch(r"[^\s@]+@[^\s@]+\.[^\s@]+",email): raise ValueError("Email không hợp lệ.")
        if any(x['CVNo']!=cv and x['EmailAddress'].casefold()==email.casefold() for x in self.candidates()): raise ValueError("Email đã tồn tại.")
        try:
            years=int(years) if years.strip() else None
            if years is not None and not 0<=years<=2147483647: raise ValueError()
        except ValueError: raise ValueError("Kinh nghiệm phải là số nguyên không âm.")
        try:
            salary=Decimal(salary) if salary.strip() else None
            if salary is not None and (not salary.is_finite() or not 0<=salary<=Decimal('9999999999999999.99') or salary!=salary.quantize(Decimal('.01'))): raise ValueError()
        except (ValueError,InvalidOperation): raise ValueError("Mức lương không hợp lệ.")
        if not set(skills)<=set(x['SkillNo'] for x in self.skills()): raise ValueError("Kỹ năng không hợp lệ.")
        self.repo.update(cv,name,email,years,None if salary is None else str(salary),skills)
