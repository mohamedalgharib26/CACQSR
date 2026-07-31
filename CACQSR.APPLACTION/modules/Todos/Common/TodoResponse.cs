using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CACQSR.APPLACTION.modules.Todos.Common
{
    public class TodoResponse
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = default!;

        public bool IsCompleted { get; set; }

        public string? UserName { get; set; }

    }
}