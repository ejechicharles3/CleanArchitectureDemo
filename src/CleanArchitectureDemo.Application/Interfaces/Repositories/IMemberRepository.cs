using CleanArchitectureDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Application.Interfaces.Repositories;
public interface IMemberRepository : IRepository<Member>
{
    Task<Member?> GetByEmailAsync(string email);
}