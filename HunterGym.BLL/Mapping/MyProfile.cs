using AutoMapper;
using HunterGym.BLL.ViewModels.MemberVM;
using HunterGym.DAL.Entities;

namespace HunterGym.BLL.Mapping
{
    public class MyProfile : Profile
    {
        public MyProfile()
        {
            CreateMap<CreateMemberVM, Member>();
            CreateMap<Member, GetAllMemberVM>();
            CreateMap<Member, GetMemberByIdVM>();
            CreateMap<UpdateMemberVM, Member>();
        }
    }
}
