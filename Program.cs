using GamesStoreAPI.Dtos;

var builder = WebApplication.CreateBuilder(args);


var app = builder.Build();

const string GetGameEndpointName = "GetGame";

List<GameDto> games =
    [
     new(
         1,
         "Street Fighter II",
         "Fighting",
         19.99M,
         new DateOnly(1992, 7 ,15)),
              new(
         2,
         "Final Fantasy XIV",
         "Roleplaying",
         59.99M,
         new DateOnly(2010, 9,30)),
              new(
         3,
         "Fifa 25",
         "Sport",
         70.99M,
         new DateOnly(2025, 5 ,16)),
    ];

// GET /games 
// return list of games
app.MapGet("/games", () => games);

// GET /games/id
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id ==  id)).WithName(GetGameEndpointName);

// POST /games
app.MapPost("/games",(CreateGameDto newGame) =>
{
    GameDto game = new(
        games.Count + 1,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
        );

    games.Add( game );

    return Results.CreatedAtRoute(GetGameEndpointName, new {id = game.Id},game);
} );

app.Run();
