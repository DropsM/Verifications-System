using EmployeeVerification.Interfaces;
using EmployeeVerification.Middleware;
using EmployeeVerification.Models;
using EmployeeVerification.Repositories;
using FirebaseAdmin; 
using FireSharp;
using FireSharp.Config;
using FireSharp.Interfaces;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IEmployee,FirebaseEmployeeRepo>();
builder.Services.AddAuthorization();


// Firebase Configuration
IFirebaseConfig config = new FirebaseConfig
{
    AuthSecret = "FIREBASE_SECRET",
    BasePath = "https://FIREBASE_URL/"
};

IFirebaseClient client = new FirebaseClient(config);

builder.Services.AddSingleton<IFirebaseClient>(client);
builder.Services.AddControllersWithViews();
// Load Firebase Service Account Key
var credentialPath = "C:\\Users\\sicel\\Videos\\EmployeeVerification (8)WFORM\\EmployeeVerification (8)WFORM\\EmployeeVerification (8)\\keys\\elevate-7fa7b-firebase-adminsdk-fbsvc-894d3e6b0f.json";
//var credentialPath = "C:\\Users\\sicel\\Videos\\EmployeeVerification (8)WFORM\\EmployeeVerification (8)\\keys\\elevate-7fa7b-firebase-adminsdk-fbsvc-894d3e6b0f.json";
Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialPath);

// At the top of Program.cs, after setting the environment variable:
if (FirebaseApp.DefaultInstance == null)
{
    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile(credentialPath)
    });
}

// ? Create Firestore with explicit credentials
var firestore = Google.Cloud.Firestore.FirestoreDb.Create("elevate-7fa7b");
builder.Services.AddSingleton(firestore);


//Add Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath= "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

// Authorization policy : require authentication by default
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EmployeeOnly", policy => policy.RequireRole("Employee"));
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});
builder.Services.AddSession();
var app = builder.Build();
app.UseSession();

app.MapDefaultControllerRoute();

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


app.UseAuthentication();
app.UseAuthorization();

//REGITER THE FIREBASE MIDDLEWARE
app.UseMiddleware<FirebaseAuthMiddleware>();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
