using HunterGym.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.DAL.Repo.Abstraction
{
    public interface IMemberRepo
    {
        Task<bool> AddAsync(Member member);
        Task<bool> DeleteAsync(int id);
        Task<List<Member>> GetAllAsync();
        Task<Member> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Member member);
        Task<int> DeactivateExpiredMembersAsync();
        Task<bool> ImportMembersFromExcelAsync(Stream stream);

    }
}
