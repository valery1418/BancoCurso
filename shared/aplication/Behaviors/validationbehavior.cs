using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace aplication.behaviors



    public class Validationbehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> validators;
    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {

        if (_validators.Any())
        {
            var context = new FluentValidation.ValidationContext<TRequest> (request);
            var validatorResults = await Task.WhenAll(_validators.Select(v => v.validateAsync(context, cancellationToken)));
        }
        return await next();
    }
}
