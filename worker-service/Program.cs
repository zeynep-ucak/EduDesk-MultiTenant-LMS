using Microsoft.EntityFrameworkCore;
using WorkerService;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddHostedService<Worker>();
builder.Services.AddHostedService<SlaMonitorWorker>();
builder.Services.AddHostedService<ExamReminderWorker>();
builder.Services.AddHostedService<DailyReportWorker>();
builder.Services.AddHostedService<CertificateWorker>();

var host = builder.Build();
host.Run();
