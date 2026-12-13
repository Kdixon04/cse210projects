using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Learning C# Basics", "Code Academy", 720);
        video1.AddComment(new Comment("Justin Castor", "This video is great!"));
        video1.AddComment(new Comment("Alex Morgan", "The examples were easy to follow."));
        video1.AddComment(new Comment("Jordan Lee", "I learned how to use classes."));
        videos.Add(video1);

        Video video2 = new Video("How to Make Homemade Pizza", "Kitchen Corner", 540);
        video2.AddComment(new Comment("Morgan Smith", "The crust turned out great."));
        video2.AddComment(new Comment("Casey Brown", "I will try this recipe this weekend."));
        video2.AddComment(new Comment("Riley Davis", "The cooking time was just right."));
        videos.Add(video2);

        Video video3 = new Video("Beginner Photography Tips", "Creative Lens", 900);
        video3.AddComment(new Comment("Jamie Wilson", "The lighting tips were useful."));
        video3.AddComment(new Comment("Drew Miller", "I finally understand the rule of thirds."));
        video3.AddComment(new Comment("Sam Taylor", "This gave me ideas for my next photos."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Number of comments: {video.GetCommentCount()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.GetCommentName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}
