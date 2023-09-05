using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "TitleDto")]

    [KnownType(typeof(TitleDto))]
    public class TitleDto
    {

        [DataMember]
        public int IdTitle { get; set; }
        [DataMember]
        public string Abbreviation { get; set; }
        [DataMember]
        public string TitleDescription { get; set; }
        [DataMember]
        public int IdGender { get; set; }
    }

    public class TitleDtoMapper
    {
        public Title MapToModel(TitleDto dto)
        {
            return new Title
            {
                IdTitle = dto.IdTitle,
                Abbreviation = dto.Abbreviation,
                TitleDescription = dto.TitleDescription,
                IdGender = dto.IdGender
            };
        }

        public TitleDto MapToDto(Title model)
        {
            return new TitleDto
            {
                IdTitle = model.IdTitle,
                Abbreviation = model.Abbreviation,
                TitleDescription = model.TitleDescription,
                IdGender = model.IdGender
            };
        }
    }

}
