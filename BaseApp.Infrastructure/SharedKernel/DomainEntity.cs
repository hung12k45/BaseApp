using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseApp.Infrastructure.SharedKernel
{
    public abstract class DomainEntity<T>
    {
        public required T Id { get; set; }

        public bool IsTransient()
        {
            return EqualityComparer<T>.Default.Equals(Id, default(T));
        }
    }
}
