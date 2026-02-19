using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IAM.Application.Models
{
    public class PutMemberDto
    {
        public Guid IdpObjectId { get; set; }

        public int CustomerNumber { get; set; }

        public string? Email { get; set; }

        public string? AuthenticationPhoneNumber { get; set; }
    }
}
