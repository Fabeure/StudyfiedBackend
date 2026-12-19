using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MongoDbGenericRepository.Attributes;


namespace StudyfiedBackend.Models
{
    // Old documents still have a Topic field.
    [BsonIgnoreExtraElements]
    [CollectionName("Resume")]
    public class Resume
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
    
        public string? UserId { get; set; }

        
        public IList<string> ResumeContents { get; set; }
    
        public Resume()
        {
            this.ResumeContents = new List<string>();
            this.UserId = UserIds.NotAssigned;
        }   

        public bool IsOwnedBy(string userId)
        {
            return this.UserId == userId;
        }

        public bool IsCompleteFor(int numberOfPages)
        {
            return numberOfPages > 0
                && ResumeContents.Count == numberOfPages
                && ResumeContents.All(pageResume => !string.IsNullOrEmpty(pageResume));
        }

    }
}
