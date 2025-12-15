using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Common.Exceptions
{
    public class NotFoundException : AppException
    {
        public NotFoundException() : base(){}

        public NotFoundException(string message) : base(message){}

        public NotFoundException(string message, Exception innerException)
            : base(message, innerException){}

        public NotFoundException(string entityName, object key)
            : base($"Сущность '{entityName}' с ключом '{key}' не найдена")
        {
            EntityName = entityName;
            Key = key;
        }

        public string? EntityName { get; }
        public object? Key { get; }
    }
}
