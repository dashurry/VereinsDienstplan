using Api.Contracts;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class MemberEndpoints
{
    public static RouteGroupBuilder MapMemberEndpoints(this WebApplication app)
    {
        // Any authenticated member may browse the roster; only admins may mutate it.
        var group = app.MapGroup("/members").WithTags("Members").RequireAuthorization();

        group.MapGet("/", GetAll);
        group.MapGet("/{id:guid}", GetById);
        group.MapPut("/{id:guid}", Update).RequireAuthorization("Admin");
        group.MapDelete("/{id:guid}", Delete).RequireAuthorization("Admin");

        return group;
    }

    private static async Task<Ok<List<MemberDto>>> GetAll(AppDbContext db)
    {
        var members = await db.Members
            .OrderBy(m => m.LastName)
            .ThenBy(m => m.FirstName)
            .ToListAsync();

        return TypedResults.Ok(members.Select(ToDto).ToList());
    }

    private static async Task<Results<Ok<MemberDto>, NotFound>> GetById(Guid id, AppDbContext db)
    {
        var member = await db.Members.FindAsync(id);

        return member is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(ToDto(member));
    }

    private static async Task<Results<Ok<MemberDto>, NotFound, Conflict<string>, ValidationProblem>> Update(
        Guid id,
        UpdateMemberRequest request,
        AppDbContext db)
    {
        var member = await db.Members.FindAsync(id);
        if (member is null)
            return TypedResults.NotFound();

        // email is unique in the DB
        // reject a collision before EF throws a 500
        if (!string.Equals(request.Email, member.Email, StringComparison.OrdinalIgnoreCase)
            && await db.Members.AnyAsync(m => m.Email == request.Email))
            return TypedResults.Conflict("Ein Mitglied mit dieser E-Mail existiert bereits.");

        // a demotion (admin → non-admin) must not remove the club's last administrator
        if (member.IsAdmin && !request.IsAdmin && await IsLastAdmin(db, member))
            return TypedResults.Conflict("Der letzte Administrator kann nicht herabgestuft werden.");

        member.FirstName = request.FirstName;
        member.LastName = request.LastName;
        member.Email = request.Email;
        member.IsAdmin = request.IsAdmin;

        await db.SaveChangesAsync();

        return TypedResults.Ok(ToDto(member));
    }

    private static async Task<Results<NoContent, NotFound, Conflict<string>>> Delete(
        Guid id,
        AppDbContext db)
    {
        var member = await db.Members.FindAsync(id);
        if (member is null)
            return TypedResults.NotFound();

        // deleting the last administrator would lock everyone out of member management
        if (await IsLastAdmin(db, member))
            return TypedResults.Conflict("Der letzte Administrator kann nicht gelöscht werden.");

        // this also removes the member's shift assignments
        db.Members.Remove(member);
        await db.SaveChangesAsync();

        return TypedResults.NoContent();
    }

    // the club must always keep at least one administrator
    // both Update (demotion) and Delete call this.
    // returns true when `member` is the only admin left, so removing or demoting them would leave zero admins.
    private static async Task<bool> IsLastAdmin(AppDbContext db, Member member)
    {
        if (!member.IsAdmin)
            return false;

        return !await db.Members.AnyAsync(m => m.IsAdmin && m.Id != member.Id);
    }

    private static MemberDto ToDto(Member member) => new(
        member.Id,
        member.FirstName,
        member.LastName,
        member.Email,
        member.IsAdmin,
        member.CreatedAtUtc);
}
