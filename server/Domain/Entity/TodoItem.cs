using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class TodoItem : BaseEntity
    {
        public required string Title { get; set; }
        [MinLength(10)]
        public required string Description { get; set; }
        public bool IsCompleted { get; set; } = false;
        public int? CategoryId { get; set; }
        public PriorityLevelEnum PriorityLevel { get; set; } = PriorityLevelEnum.Low;
        public Category? Category { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        
        public enum PriorityLevelEnum
        {
            Low,
            Medium,
            High
        }
    }
}