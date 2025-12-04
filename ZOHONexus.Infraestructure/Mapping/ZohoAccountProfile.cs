using AutoMapper;
using ZOHONexus.Infraestructure.Model.SAP;
using ZOHONexus.Infraestructure.Model.ZOHO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOHONexus.Infraestructure.Mapping
{
    public class ZohoAccountProfile: Profile
    {
        public ZohoAccountProfile()
        {
            CreateMap<ZohoAccount, MdoBusinessPartners>()
                .ForMember(dest => dest.CardName, opt => opt.MapFrom(src => src.Account_Name))                
                .ForMember(dest => dest.Cellular, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.CardCode, opt => opt.MapFrom(src => src.SAP_Business_Partner_Code))
                .ReverseMap(); 
        }
    }
}
