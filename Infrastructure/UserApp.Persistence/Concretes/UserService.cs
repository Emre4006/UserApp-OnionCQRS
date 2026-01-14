using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserApp.Application.Abstractions;
using UserApp.Domain.Entities;

namespace UserApp.Persistence.Concretes;

public class UserService : IUserService
{
    public List<User> GetUsers()
    
        => new() 
        {
         new() { 
         id = Guid.NewGuid(), name = "Johdn", surname = "asd",email = "asadaqsd"},
                 new() {
         id = Guid.NewGuid(), name = "Jodhn", surname = "Dasda",email = "asdasedd"},
                         new() {
         id = Guid.NewGuid(), name = "Joshn", surname = "asdasd",email = "asdacasd"},
                                 new() {
         id = Guid.NewGuid(), name = "Johdn", surname = "Doasdae",email = "adsxdassd"},
                                         new() {
         id = Guid.NewGuid(), name = "Joahn", surname = "Doasdase",email = "asdzsdasd"}
        };
    
}
