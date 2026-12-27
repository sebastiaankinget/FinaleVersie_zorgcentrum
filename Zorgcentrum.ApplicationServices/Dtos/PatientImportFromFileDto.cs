using System;
using System.Collections.Generic;
using System.Text;
using Zorgcentrum.BuildingBlocks.Result;

namespace Zorgcentrum.ApplicationServices.Dtos;

public record ImportedPatientDto(string rijksregisternummer, string naam, string voornaam, string[] afdelingen);

public record PatientImportFromFileDto(int LineNumber, string RawText, Result<ImportedPatientDto> PatientDtoResult);


