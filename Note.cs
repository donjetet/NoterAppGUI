using System;

namespace NoterAppGUI
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public override string ToString()
        {
            var date = UpdatedAt ?? CreatedAt;
            return $"{Title}   [{date:MMM d, yyyy}]";
        }
    }
}
