using Microsoft.EntityFrameworkCore;
using minimal_api.Data;
using minimal_api.Model;
using minimal_api.Model.DTO;

namespace minimal_api.Endpoints
{
    public static class UserEndpoints
    {
        public static void MapUserEndpoints(this WebApplication app)
        {
            app.MapPost("/user", async (AddUserDTO userDto, DbContextFile context) =>
            {
                var user = new User
                {
                    name = userDto.name,
                    age = userDto.age
                };

                await context.Users.AddAsync(user);
                await context.SaveChangesAsync();
                return TypedResults.Ok(user);
            });

            app.MapGet("/user", async (DbContextFile context) =>
            {
                var users = await context.Users.AsNoTracking().ToListAsync();
                var dto = users.Select(i => new ReadUserDTO
                {
                    name = i.name,
                    age = i.age
                });
                return TypedResults.Ok(dto);
            });

            app.MapPut("/user/{id}", async (int id, UpdateUserDTO updateDto, DbContextFile context) =>
            {
                var getUser = await context.Users.FindAsync(id);
                if (getUser == null)
                {
                    return Results.NotFound();
                }
                getUser.name = updateDto.name;
                getUser.age = updateDto.age;
                await context.SaveChangesAsync();
                return Results.Ok("User added successfully");
            });

            app.MapDelete("/user/{id}", async (int id, DbContextFile context) =>
            {
                var user = await context.Users.FindAsync(id);
                if (user == null)
                {
                    return Results.NotFound();
                }
                context.Users.Remove(user);
                await context.SaveChangesAsync();
                return Results.Ok("Deleted Successfully");
            });
        }
    }
}
