using ECommerceG02.Domain.Exceptions;
using ECommerceG02.Shared.ErrorModels;

namespace ECommerceG02.Web.Custom_MiddleWares
{
    public class CustomExceptionMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<CustomExceptionMiddleware> logger;

        public CustomExceptionMiddleware(RequestDelegate Next,ILogger<CustomExceptionMiddleware>logger)
        {
            next = Next;
            this.logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next.Invoke(context);
                if (context.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    #region Response Body
                    //Response Object
                    var Response = new ErrorToReturn()
                    {
                        StatudCode = StatusCodes.Status404NotFound,
                        Message = $"End Point {context.Request.Path} Is Not Found",
                    };

                    //Return Object Json
                    await context.Response.WriteAsJsonAsync(Response);

                    #endregion


                }
            }
            catch (Exception ex) 
            {
                logger.LogError(ex, ex.Message);
                #region Responce Header
                //Set Status Code For Response
                context.Response.StatusCode = ex switch
                { 
                  NotFoundException => StatusCodes.Status404NotFound,
                  UnAuthorizedException=> StatusCodes.Status401Unauthorized,
                    _ => StatusCodes.Status500InternalServerError
                };
                //Set Content Type For Response
                context.Response.ContentType="application/json";
                #endregion

                #region Response Body
                //Response Object
                var Response = new ErrorToReturn()
                {
                    StatudCode = context.Response.StatusCode,
                    Message = ex.Message,
                };

                //Return Object Json
                await context.Response.WriteAsJsonAsync(Response);

                #endregion

            }
        }
    }
}
