using System;
using System.Collections.Generic;
using System.Text;

namespace LoginApi.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
