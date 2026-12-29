using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            MapClinics();        
        }

        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto,ClinicDto>();
            CreateMap<UpdateClinicDto, ClinicDto>();
        }
    }
}
