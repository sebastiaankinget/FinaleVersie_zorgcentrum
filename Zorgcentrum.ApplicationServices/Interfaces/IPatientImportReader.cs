using System;
using System.Collections.Generic;
using System.Text;
using Zorgcentrum.ApplicationServices.Dtos;

namespace Zorgcentrum.ApplicationServices.Interfaces
{
    public interface IPatientImportReader
    {
        IReadOnlyCollection<PatientImportFromFileDto> Read(string fileName);
    }

}
