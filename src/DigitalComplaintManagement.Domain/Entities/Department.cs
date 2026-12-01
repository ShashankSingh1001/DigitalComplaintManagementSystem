using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalComplaintManagement.Domain.Entities
{
    public sealed class Department
    {
        private Department() { }
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }
        public static Department Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Department name is required.",
                    nameof(name));

            if (name.Trim().Length > 100)
                throw new ArgumentException(
                    "Department name cannot exceed 100 characters.",
                    nameof(name));
            return new Department
            {
                Id = Guid.NewGuid(),
                Name = name.Trim(),
                IsActive = true
            };
        }
        public void Rename(string name)
        {
            if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length > 100)
                throw new ArgumentException(
                    "Department name must contain between 1 and 100 characters.",
                    nameof(name));

            Name = name.Trim();
        }
        public void Activate()
        {
            IsActive = true;
        }
        public void Deactivate()
        {
            IsActive = false;
        }

    }
    
}
