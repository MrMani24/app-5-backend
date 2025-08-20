using app_5_backend.DBContextes;
using app_5_backend.DTOs.Common;
using app_5_backend.DTOs.Members;
using app_5_backend.Entites;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCors();
builder.Services.AddDbContext<App5DB>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors(policy =>
{
    policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin();
});
app.UseHttpsRedirection();

app.MapGet("members/list", ([FromServices] App5DB db) =>
{
    return db.Members.Select(b => new MembersListDto
    {
        Id = b.Guid,
        Firstname = b.Firstname,
        Lastname = b.Lastname,
        Wealth = b.Wealth,
        ProfileImg = "person.webp",
        Title = b.Title,
    }).ToList();
});
app.MapGet("members/login", ([FromServices] App5DB db) =>
{
    return db.Members.Select(b => new MemberLoginDto
    {
        Username = b.Username,
        Password = b.Password
    }).ToList();
});
app.MapPost("member/create", (App5DB db, MemberCreateDto memberCreateDto) =>
{
    var MEmber = new Member
    {
        Firstname = memberCreateDto.Firstname,
        Lastname = memberCreateDto.Lastname,
        Title = memberCreateDto.Title,
        Wealth = memberCreateDto.Wealth,
        ProfileImg = "person.webp",
        Username = memberCreateDto.Username,
        Password = memberCreateDto.Password
    };
    db.Members.Add(MEmber);
    db.SaveChanges();
    db.SaveChanges();
    return new CommonResultDto
    {
        Massage = "Member Creatd!",
        Successfull = true
    };
});
app.MapPut("member/update/{guid}", (string guid, MemberUadateDtos memberUadateDtos, App5DB db) =>
{
    var selMember = db.Members.FirstOrDefault(m => m.Guid == guid);
    if (selMember == null)
    {
        return new CommonResultDto
        {
            Massage = "Member Not Found",
            Successfull = false
        };
    }
    selMember.Firstname = memberUadateDtos.Firstname;
    selMember.Lastname = memberUadateDtos.Lastname;
    selMember.Title = !string.IsNullOrEmpty(memberUadateDtos.Title) ? memberUadateDtos.Title : ".....";
    // selMember.ProfileImg = memberUadateDtos.ProfileImg;
    selMember.Wealth = memberUadateDtos.Wealth;
    db.SaveChanges();
    return new CommonResultDto
    {
        Massage = "Member Uadated!",
        Successfull = true
    };
});
app.MapDelete("member/remove/{guid}", ([FromRoute] string guid, [FromServices] App5DB db) =>
{
    var book = db.Members.FirstOrDefault(m => m.Guid == guid);
    if (book == null)
    {
        return new CommonResultDto
        {
            Successfull = false,
            Massage = "Member not Fonud!"
        };
    }
    db.Members.Remove(book);
    db.SaveChanges();
    return new CommonResultDto
    {
        Successfull = true,
        Massage = "Member Remove!"
    };
});
app.Run();
