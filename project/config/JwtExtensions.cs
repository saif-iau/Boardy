using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.JsonWebTokens; 
namespace MyProject.Extensions
{
    public static class JwtExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            var jwtSettings = config.GetSection("Jwt");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            _ = services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,
                        NameClaimType = JwtRegisteredClaimNames.Sub,
                        RoleClaimType = ClaimTypes.Role,
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var authHeader = context
                                .HttpContext.Request.Headers["Authorization"]
                                .FirstOrDefault();
                            Console.WriteLine($"🔍 Raw Authorization header: '{authHeader}'");
                            Console.WriteLine(
                                $"🔍 Token extracted by middleware: '{context.Token}'"
                            );
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = context =>
                        {
                            Console.WriteLine("✅ Token validated successfully!");
                            Console.WriteLine(
                                $"✅ User: {context.Principal.Identity?.Name ?? "no name"}"
                            );
                            foreach (var claim in context.Principal.Claims)
                            {
                                Console.WriteLine($"   Claim: {claim.Type} = {claim.Value}");
                            }
                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine("❌ Authentication FAILED!");
                            Console.WriteLine($"❌ Exception: {context.Exception.Message}");
                            Console.WriteLine(
                                $"❌ Exception Type: {context.Exception.GetType().Name}"
                            );

                            // Check for specific JWT exceptions
                            if (context.Exception is SecurityTokenValidationException stve)
                            {
                                Console.WriteLine(
                                    $"❌ Validation Exception Details: {stve.Message}"
                                );
                            }
                            if (context.Exception is SecurityTokenSignatureKeyNotFoundException)
                            {
                                Console.WriteLine("❌ Signature key not found or invalid");
                            }
                            if (context.Exception is SecurityTokenInvalidSignatureException)
                            {
                                Console.WriteLine("❌ Invalid signature - key mismatch");
                            }

                            return Task.CompletedTask;
                        },
                        OnChallenge = context =>
                        {
                            Console.WriteLine($"❌ CHALLENGE triggered!");
                            Console.WriteLine($"❌ Error: '{context.Error}'");
                            Console.WriteLine($"❌ Error Description: '{context.ErrorDescription}'");
                            Console.WriteLine(
                                $"❌ Auth Result: {context.AuthenticateFailure?.Message}"
                            );
                            return Task.CompletedTask;
                        },
                    };
                    ;
                });

            services.AddAuthorization();
            return services;
        }
    }
}
