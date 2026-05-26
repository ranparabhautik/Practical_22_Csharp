using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDAL.Model.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
