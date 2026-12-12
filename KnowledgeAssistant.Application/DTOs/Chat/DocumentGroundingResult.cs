using System;
using System.Collections.Generic;
using System.Text;

namespace KnowledgeAssistant.Application.DTOs.Chat
{
    public class DocumentGroundingResult
    {
        public bool CanAnswer { get; set; }

        public bool IsGrounded { get; set; }

        public string Reason { get; set; } = string.Empty;

        public List<string> MissingInformation { get; set; } = [];

        public List<string> UnsupportedClaims { get; set; } = [];
    }
}
