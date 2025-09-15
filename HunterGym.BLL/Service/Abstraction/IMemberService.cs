using HunterGym.BLL.ViewModels.MemberVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.BLL.Service.Abstraction
{
    public interface IMemberService
    {
        Task<bool> AddAsync(CreateMemberVM membervm);
        Task<bool> DeleteAsync(int id);
        Task<List<GetAllMemberVM>> GetAllAsync();
        Task<GetMemberByIdVM> GetByIdAsync(int id);
        Task<bool> UpdateAsync(UpdateMemberVM membervm);
        Task<int> DeactivateExpiredMembersAsync();
        Task<bool> ImportMembersFromExcelAsync(Stream stream);
    }
}
