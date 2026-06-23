using HandoverTrackingSystem.Models;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;

namespace Application.Helpers.JWT;
/*
public class JwtHelper : ITokenHelper
{
    private DateTime _accessTokenExpiration;

    public JwtHelper()
    {
    }
        
    public SecurityKey CreateSecurityKey(string securityKey)
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));
    }

    public SigningCredentials CreateSigningCredentials(SecurityKey securityKey)
    {
        return new(securityKey, SecurityAlgorithms.HmacSha512Signature);
    }

    public JwtSecurityToken CreateJwtSecurityToken(TokenOptions tokenOptions, User user,
                                                    SigningCredentials signingCredentials)
    {
        return new(tokenOptions.Issuer, tokenOptions.Audience,
            expires: DateTime.Now.AddMinutes(1440), notBefore: DateTime.UtcNow, claims: SetClaims(user),
            signingCredentials: signingCredentials);
    }

    public AccessToken CreateToken(User user)
    {
        _accessTokenExpiration = DateTime.Now.AddMinutes(1440);
        SecurityKey securityKey = CreateSecurityKey("nijat123");
        SigningCredentials signingCredentials = CreateSigningCredentials(securityKey);
        JwtSecurityToken jwt = CreateJwtSecurityToken(_tokenOptions, user, signingCredentials, operationClaims)
    }

    \//SecurityKey securityKey = SecurityKeyHelper ---

    private IEnumerable<Claim> SetClaims(User user)
    {
        List<Claim> claims = new List<Claim>();

        claims.AddNameIdentifier(user.Id.ToString()); 
        claims.AddEmail(user.Email);
        claims.AddName($"{user.FullName}");

        return claims;
    }

}
*/