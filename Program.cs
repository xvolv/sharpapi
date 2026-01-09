// 1. Create the WebApplication builder
//    - Loads configuration, logging, environment, DI
//    - Uses command-line arguments
//    (write the CreateBuilder line here)

var builder = WebApplication.CreateBuilder(args);


// 2. Register services in the DI container
//    - Minimal API endpoint discovery
//    - Swagger/OpenAPI generation
//    (write service registration here)

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// 3. Build the application
//    - After this point, services are frozen
//    (write the Build call here)
var app  = builder.Build();



// 4. Enable development-only middleware
//    - Swagger JSON
//    - Swagger UI
//    - Must NOT run in production
//    (write the environment check and middleware here)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}




// 5. Create in-memory data storage
//    - Temporary list acting as a database
//    (declare the list here)

 List<Pokemon> pokemons= new List<Pokemon>();

// 6. GET endpoint
//    - Returns all items
//    - Route: /pokemon
//    (map the GET endpoint here)
app.MapGet("/pokemon",()=>{
    return Results.Ok(pokemons);
});


// 7. GET by name endpoint
//    - Route parameter: name
//    - Case-insensitive search
//    - 200 if found, 404 if not
//    (map the GET-by-name endpoint here)

//C:\Users\salhadin\OneDrive\Desktop\pokemon\PokemonMinimaAPI\Program.cs(68,3): error CS1002: ; expected
app.MapGet("/pokemon/{name}",(String name)=>{
    var pokemon = pokemons.FirstOrDefault(p=>p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
   if(pokemon != null){
    return Results.Ok(pokemon);
   } else {
    return Results.NotFound();
   }
});


// 8. POST create endpoint
//    - Accepts object from request body
//    - Adds to list
//    - Returns 201 Created
//    (map the POST endpoint here)
app.MapPost("/pokemon",(Pokemon newPokemon)=>{
    pokemons.Add(newPokemon);
    return Results.Created($"/pokemon/{newPokemon.Name}", newPokemon);
});




// 9. DELETE endpoint
//    - Removes item by name
//    - Returns 404 if missing
//    - Returns updated list if deleted
//    (map the DELETE endpoint here)

app.MapDelete("/pokemon/{name}",(String name)=>{
var PokemonToDelete = pokemons.FirstOrDefault(p=>p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
//remove if found
if(PokemonToDelete is not null){
    pokemons.Remove(PokemonToDelete);
    return Results.Ok(pokemons);
}
return Results.NotFound();

});


// 10. POST action endpoint
//     - Route: /pokemon/{name}/train/{amount}
//     - Modifies existing object
//     - Returns updated object
//     (map the training endpoint here)

app.MapPost("/pokemon/{name}/train/{amount}",(String name, int amount)=>{
    var pokemon= pokemons.FirstOrDefault(p=>p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    if(pokemon is not null){
        pokemon.GainExperience(amount);
        return Results.Ok(pokemon);
    }
    return Results.NotFound();
});



// 11. Start the application
//     - Begin listening for HTTP requests
//     (write the Run call here)

app.Run();
