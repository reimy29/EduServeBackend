using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;

namespace EduServer_Plataform.Converts
{
    public class TimeOnlyConverter : ValueConverter<TimeOnly, TimeSpan>
    {
        public TimeOnlyConverter() : base(
             timeOnly => timeOnly.ToTimeSpan(),
             timeSpan => TimeOnly.FromTimeSpan(timeSpan))
        { }
    }
}
