using AutoMapper;
using HunterGym.BLL.Service.Abstraction;
using HunterGym.BLL.ViewModels.MemberVM;
using HunterGym.DAL.Entities;
using HunterGym.DAL.Repo.Abstraction;
using HunterGym.DAL.Repo.Implementation;

namespace HunterGym.BLL.Service.Implementation
{
    public class MemberService : IMemberService
    {

        private readonly IMemberRepo _MemberRepo;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepo MemberRepo, IMapper mapper) 
        {
            _MemberRepo = MemberRepo;
            _mapper = mapper;
        }

        public async Task<bool> AddAsync(CreateMemberVM membervm)
        {
            if (membervm != null)
            {
                var result = _mapper.Map<Member>(membervm);
                return await _MemberRepo.AddAsync(result);
            }
            return false;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _MemberRepo.DeleteAsync(id);
        }

        public async Task<List<GetAllMemberVM>> GetAllAsync()
        {
            var result = await _MemberRepo.GetAllAsync();
            var newData = _mapper.Map<List<GetAllMemberVM>>(result);
            return newData;
        }

        public async Task<GetMemberByIdVM> GetByIdAsync(int id)
        {
            var result = await _MemberRepo.GetByIdAsync(id);
            var newData = _mapper.Map<GetMemberByIdVM>(result);
            return newData;
        }



        public async Task<bool> UpdateAsync(UpdateMemberVM membervm)
        {
            if (membervm == null) return false;

            var existingMember = await _MemberRepo.GetByIdAsync(membervm.Id);
            if (existingMember == null) return false; // or throw exception

            // Map properties from VM to entity
            _mapper.Map(membervm, existingMember);

            return await _MemberRepo.UpdateAsync(existingMember);
        }

        public async Task<int> DeactivateExpiredMembersAsync()
        {
            return await _MemberRepo.DeactivateExpiredMembersAsync();
        }
        public async Task<bool> ImportMembersFromExcelAsync(Stream stream)
        {
            return await _MemberRepo.ImportMembersFromExcelAsync(stream);
        }
    }
}

