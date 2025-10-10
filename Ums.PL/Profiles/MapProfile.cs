using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Ums.DAL.Identity_Model;
using Ums.PL.ModelsViews.Identity;

namespace Ums.PL.Profiles
{
    public class MapProfile:Profile
    {
        public MapProfile()
        {
            CreateMap<IdentityRole, RolesModelView>().
                ForMember(des=>des.RoleId,o=>o.MapFrom(src=>src.Id))
                .ForMember(des=>des.RoleName,o=>o.MapFrom(src=>src.Name));
            
            CreateMap<RolesModelView, IdentityRole>();
            CreateMap<ApplicationUser, UserDetails>();
        }

    }
}
