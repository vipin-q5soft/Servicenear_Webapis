using System;
using System.Collections.Generic;

namespace Servicenear.BussinessCore.Implementations.AI_Queries
{
    // You might need to adjust these based on the exact full response structure
    public class GeminiResponse
    {
        public List<Candidate> Candidates { get; set; }
        // Add PromptFeedback etc. if you need them
    }

    public class Candidate
    {
        public Content Content { get; set; }
        public string FinishReason { get; set; }
        public int Index { get; set; }
        public List<SafetyRating> SafetyRatings { get; set; }
    }

    public class Content
    {
        public List<Part> Parts { get; set; }
        public string Role { get; set; }
    }

    public class Part
    {
        public string Text { get; set; }
    }

    public class SafetyRating
    {
        public string Category { get; set; }
        public string Probability { get; set; }
    }

}
