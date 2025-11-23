using Microsoft.EntityFrameworkCore;
using Pawchums.Data;
using Pawchums.Repositories;
using Pawchums.Mapping;
using Microsoft.AspNetCore.Identity;
using Pawchums.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Pawchums.Areas.Identity.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient();
// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DbContext for identity with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationDbContextConnection")));

// Add DbContext with SQL Server
builder.Services.AddDbContext<RequestRescueDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<PawchumsUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>() 
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Add repository
builder.Services.AddScoped<IRequestRescueRepository, RequestRescueRepository>();

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

//Add Email Sender Services
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.Configure<AuthMessageSenderOptions>(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication(); // Ensure authentication middleware is added
app.UseAuthorization();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Requestrescues}/{action=index}/{id?}");
//register razor pages to use login and signup pages
app.MapRazorPages();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new[] { "Admin","Rescuer" };
    foreach(var role in roles)
    {
        //check if the role already exists because we dont want the role to be 
        //created everytime we start our application. if it doesnot exists
        //make the role using CreateAsync().
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}
//After creating role lets create an Account for admin that will be constant all 
//the time 
using(var scope = app.Services.CreateScope())
{
    var userManager =
        scope.ServiceProvider.GetRequiredService<UserManager<PawchumsUser>>();
    string firstName = "Raj";
    string lastName = "Neupane";
    string email = "rajneupane635@gmail.com";
    string password = "The-one-th@t-got-@w@y87";
    //check if the account already exists, if yes no need to create everytime
    if(await userManager.FindByEmailAsync(email) == null)
    {
        //if it doesnot exist then create a new identity user or account.
        var user = new PawchumsUser();
        user.FirstName = firstName;
        user.LastName = lastName;
        user.UserName = email;
        user.Email = email;
        user.EmailConfirmed = true;
        await userManager.CreateAsync(user, password);
        await userManager.AddToRoleAsync(user, "Admin"); //adding account 
        //rajneupane635@gmail.com to Admin role.
    }
}

    app.Run();
