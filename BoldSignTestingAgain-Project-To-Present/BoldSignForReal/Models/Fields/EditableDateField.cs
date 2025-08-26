namespace BoldSignForReal.Models.Fields
{
    public class EditableDateField
    {
        public EditableDateField(int pagenumber)
        {
            this.PageNumber = pagenumber;
            this.Width = 125;
            this.Height = 30;
        }

        public string Id { get; set; } = Guid.NewGuid().ToString();

        public float X { get; set; }

        public float Y { get; set; }

        public bool Required { get; set; }

        public int PageNumber { get; set; }

        public string Role { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }
    }
}