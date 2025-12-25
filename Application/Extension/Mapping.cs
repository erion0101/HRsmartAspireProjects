using Application.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Extension
{
    public static class Mapping
    {
        public static Description MapingDescription(this DescriptionDto source)
        {
            if (source == null) return null;
            return new Description
            {
                Requirements = source.Requirements,
                RoleDescription = source.RoleDescription,
                Accountability = source.Accountability,
                PreferredQualifications = source.PreferredQualifications,
                Benefits = source.Benefits
            };
        }
    }
}
