using Ydb.Sdk.Ado;

var backendVersion = Environment.GetEnvironmentVariable("BACKEND_VERSION") ?? "1.0.0";
var ydbEndpoint = Environment.GetEnvironmentVariable("YDB_ENDPOINT") ?? throw new Exception("YDB_ENDPOINT not set");
var ydbDatabase = Environment.GetEnvironmentVariable("YDB_DATABASE") ?? throw new Exception("YDB_DATABASE not set");
var isAnonymous = Environment.GetEnvironmentVariable("YDB_ANONYMOUS") == "true";
var saKeyFile = Environment.GetEnvironmentVariable("SA_KEY_FILE");
var instanceId = Guid.NewGuid().ToString("N")[..8];

var uri = new Uri(ydbEndpoint);
var useTls = uri.Scheme == "grpcs";

var csBuilder = new YdbConnectionStringBuilder
{
    Host = uri.Host,
    Port = uri.Port > 0 ? uri.Port : (useTls ? 2135 : 2136),
    Database = ydbDatabase,
    UseTls = useTls,
};

if (!isAnonymous)
{
    if (!string.IsNullOrEmpty(saKeyFile) && File.Exists(saKeyFile))
        csBuilder.ServiceAccountKeyFilePath = saKeyFile;
    else
        csBuilder.EnableMetadataCredentials = true;
}

await using var ydb = new YdbDataSource(csBuilder.ConnectionString);

// инициализируем базу данных и выходим
if (args.Contains("--init-db"))
{
    await using var conn = await ydb.OpenConnectionAsync();
    await using var cmd = new YdbCommand(@"
        CREATE TABLE IF NOT EXISTS cheers (
            id Utf8 NOT NULL,
            name Utf8,
            team Utf8,
            message Utf8,
            created_at Utf8,
            PRIMARY KEY (id)
        );", conn);
    await cmd.ExecuteNonQueryAsync();
    Console.WriteLine("Schema created.");
    return;
}

var app = WebApplication.Create(args);

// будем знать на какой реплике мы находимся
app.MapGet("/api/health", () => new
{
    status = "ok",
    version = backendVersion,
    instance_id = instanceId,
});

// получаем кричалки из YDB
app.MapGet("/api/cheers", async () =>
{
    await using var conn = await ydb.OpenConnectionAsync();
    await using var cmd = new YdbCommand(
        "SELECT id, name, team, message, created_at FROM cheers ORDER BY created_at DESC LIMIT 100;",
        conn);
    await using var reader = await cmd.ExecuteReaderAsync();

    var rows = new List<object>();
    while (await reader.ReadAsync())
    {
        rows.Add(new
        {
            id = reader.GetString(0),
            name = reader.GetString(1),
            team = reader.GetString(2),
            message = reader.GetString(3),
            created_at = reader.GetString(4),
        });
    }

    return Results.Ok(new { items = rows, version = backendVersion, instance_id = instanceId });
});

// добавляем кричалку в YDB
app.MapPost("/api/cheers", async (CheerRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Name) ||
        string.IsNullOrWhiteSpace(req.Team) ||
        string.IsNullOrWhiteSpace(req.Message))
        return Results.BadRequest("bad request");

    var id = Guid.NewGuid().ToString();
    var now = DateTime.UtcNow.ToString("o");

    await using var conn = await ydb.OpenConnectionAsync();
    await using var cmd = new YdbCommand(@"
        DECLARE $id AS Utf8;
        DECLARE $name AS Utf8;
        DECLARE $team AS Utf8;
        DECLARE $message AS Utf8;
        DECLARE $created_at AS Utf8;
        INSERT INTO cheers (id, name, team, message, created_at)
        VALUES ($id, $name, $team, $message, $created_at);", conn);

    cmd.Parameters.Add(new YdbParameter("$id", id));
    cmd.Parameters.Add(new YdbParameter("$name", req.Name.Trim()));
    cmd.Parameters.Add(new YdbParameter("$team", req.Team.Trim()));
    cmd.Parameters.Add(new YdbParameter("$message", req.Message.Trim()));
    cmd.Parameters.Add(new YdbParameter("$created_at", now));

    await cmd.ExecuteNonQueryAsync();

    return Results.Ok(new { id, version = backendVersion, instance_id = instanceId });
});

app.Run();

record CheerRequest(string Name, string Team, string Message);