using System;
private const string CONFIRMATION_TOKEN = "a4a73f94";
private const string ACCESS_TOKEN = "vk1.a.pfM5F5R42cjVjX531ERRxZ7I-JmPafMUPWZLUwFmx8mNkFTN3NbvTrJaK2dBvmV2qoju8Rlkk5Ictma9axfjSlYjINYjfNt5CzV-CuamR0yipLhaI_fTNZQA4ss-NJ78KzvuGP61hN6_rOBnJL26bDxOY8GewUPZZSxyy6Su7m2zYsZZnwZp9Tu_0AGDfL1fU7D-nJHdbqFGAVDNlAvsZA";
private const string VERSION = "5.199";
private const string ENDPOINT = "https://api.vk.com/method/";

public class Vkrequest
{
    public string? Type { get; set; }
}
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/", async (HttpContext context) =>
{
    Vkrequest? data = null;

    // Получаем данные из запроса и десериализуем Json
    try
    {
        data = await context.Request.ReadFromJsonAsync<Vkrequest>();
    }
    catch (Exception)
    {
        return Results.Ok("ok");
    }

    // Проверяем, что данные есть и в данных есть тип:
    if (data is null) return Results.Ok("ok");

    // Если тип - подтверждение, то отправляем наш токен подтверждения:
    switch (data.Type)
    {
        case "confirmation":
            return Results.Ok(CONFIRMATION_TOKEN);
        default:
            return Results.Ok("ok");
    }
});

app.Run();