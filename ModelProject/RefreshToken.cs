using System;

namespace ModelProject.DTOs
{
    public class RefreshToken
    {
        public int RefreshTokenID { get; set; }
        public int UserID { get; set; }
        public string TokenHash { get; set; }      // store the hash, not the raw token
        public DateTime CreatedAt { get; set; }
        public DateTime ExpireAt { get; set; }
        public DateTime? RevokeAt { get; set; }

        public RefreshToken() { }

        public RefreshToken(int userID, string tokenHash, DateTime expireAt)
        {
            UserID = userID;
            TokenHash = tokenHash;
            CreatedAt = DateTime.UtcNow;
            ExpireAt = expireAt;
            RevokeAt = null;
        }

        public RefreshToken(int id, int userID, string tokenHash,
                            DateTime createdAt, DateTime expireAt, DateTime? revokeAt)
        {
            RefreshTokenID = id;
            UserID = userID;
            TokenHash = tokenHash;
            CreatedAt = createdAt;
            ExpireAt = expireAt;
            RevokeAt = revokeAt;
        }
    }
}