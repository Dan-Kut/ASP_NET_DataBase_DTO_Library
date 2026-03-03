using Books.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Queries.Country;

public record GetCountryByIdQuery(int Id): IRequest<CountryEntity?>;