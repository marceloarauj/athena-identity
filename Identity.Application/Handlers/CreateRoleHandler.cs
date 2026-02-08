using AthenaUnionLibrary.ApiResponse;
using AutoMapper;
using Identity.Application.Commands;
using Identity.Application.Dto.Output;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Identity.Application.Handlers
{
    public class CreateRoleHandler(IMapper mapper) : IRequestHandler<CreateRoleCommand, AthenaApiResponse<CreateRoleResponseDto>>
    {
        public Task<AthenaApiResponse<CreateRoleResponseDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
