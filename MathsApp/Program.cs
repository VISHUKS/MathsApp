var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Run(async (HttpContext Context) =>
{
    if (Context.Request.Method == "GET" && Context.Request.Path == "/")
    {
        int firstNumber = 0, secondNumber = 0;
        string? opertaion = null;
        long? result = null;

        if (Context.Request.Query.ContainsKey("firstNumber"))
        {
            string firstNumberString = Context.Request.Query["firstNumber"][0];
            if (!string.IsNullOrEmpty(firstNumberString))
            {
                firstNumber = Convert.ToInt32(firstNumberString);
            }
            else
            {
                Context.Response.StatusCode = 400;
                await Context.Response.WriteAsync("Invaild input for 'firstNumber'\n");
            }
        }
        else
        {
            if (Context.Response.StatusCode == 200)
                Context.Response.StatusCode = 400;
            await Context.Response.WriteAsync("Invalid input for 'firstNumber'\n");
        }
        if (Context.Request.Query.ContainsKey("secondNumber"))
        {
            string secondNumberString = Context.Request.Query["secondNumber"][0];
            if (!string.IsNullOrEmpty(secondNumberString))
            {
                secondNumber = Convert.ToInt32(secondNumberString);
            }
            else
            {
                if (Context.Response.StatusCode == 200)
                    Context.Response.StatusCode = 400;
                await Context.Response.WriteAsync("Invalid input for 'secondNumber'\n");
            }
        }
        else
        {
            if (Context.Response.StatusCode == 200)
                Context.Response.StatusCode = 400;
            await Context.Response.WriteAsync("Invalid input for 'secondNumber'\n");
        }
        if (Context.Request.Query.ContainsKey("operation"))
        {
            opertaion = Convert.ToString(Context.Request.Query["operation"][0]);
            switch (opertaion)
            {
                case "add": result = firstNumber + secondNumber; break;
                case "subtract": result = firstNumber - secondNumber; break;
                case "multiply": result = firstNumber * secondNumber; break;
                case "divide": result =(secondNumber != 0) ? firstNumber / secondNumber : 0; break;
                case "mod": result = (secondNumber != 0) ? firstNumber % secondNumber : 0; break;
            }

            if (result.HasValue)
            {
                await Context.Response.WriteAsync(result.Value.ToString());
            }
            else
            {
                if (Context.Response.StatusCode == 200)
                    Context.Response.StatusCode = 400;
                await Context.Response.WriteAsync("Invalid input for 'operation'\n");
            }
        }
        else
        {
            if (Context.Response.StatusCode == 200)
                Context.Response.StatusCode = 400;
            await Context.Response.WriteAsync("Invalid input for 'operation'\n");
        }
    }
});

app.Run();

