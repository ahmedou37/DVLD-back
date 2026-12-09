using DataProject;
using ModelProject;
using ModelProject.DTOs;
using System;
using System.Collections.Generic;

namespace BisnessLayerProject
{
    public class RefreshTokenService
    {
        public static RefreshToken GetByTokenHash(string hashToken)
        {
            return RefreshTokenRepo.GetByTokenHash(hashToken);
        }

        public static string CreateRefreshToken(int userID)
        {
            if (userID <= 0) return null;

            string rawToken =TokenOpService.GenerateStringToken();
            string hash = TokenOpService.HashToken(rawToken);

            int id = RefreshTokenRepo.AddRefreshToken(new RefreshToken(userID, hash, DateTime.UtcNow.AddDays(7)));
            return id > 0 ? rawToken : null;
        }

       
        public static string RotateToken(string incomingHasToken,int userID)
        {
            string newRawToken =  TokenOpService.GenerateStringToken();
            string newHashToken = TokenOpService.HashToken(newRawToken);

            bool isRotated = RefreshTokenRepo.RotateToken(incomingHasToken, new RefreshToken(userID, newHashToken, DateTime.UtcNow.AddDays(7)));
               
            return isRotated?newRawToken: null;
        }

        public static bool RevokeRefreshToken(string rawToken)
        {
            if (string.IsNullOrWhiteSpace(rawToken)) return false;
            return RefreshTokenRepo.RevokeToken(TokenOpService.HashToken(rawToken));
        }

        public static bool RevokeAllForUser(int userID)
        {
            if (userID <= 0) return false;
            return RefreshTokenRepo.RevokeAllForUser(userID);
        }
 
        public static int DeleteExpiredTokens(int retentionDays = 30)
        {
            return RefreshTokenRepo.DeleteExpiredTokens(retentionDays);
        }

    }
}