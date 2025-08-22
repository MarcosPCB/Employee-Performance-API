using System;
using System.Collections.Generic;

namespace EPAPI.Models.DTOs
{
    public class PerformanceReviewHistoryDto
    {
        public DateTime ReviewDate { get; set; }
        public List<PerformanceReviewItemDto> ReviewItems { get; set; } = new List<PerformanceReviewItemDto>();
    }
}
