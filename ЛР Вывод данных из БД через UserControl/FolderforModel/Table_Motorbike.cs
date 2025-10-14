using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JIP_Buson_данных_ws_bfl_через_UserControl.FolderforModel
{
    [Table("Table_Motorbike")]
    public partial class Table_Motorbike
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Model { get; set; }

        [Required]
        [StringLength(100)]
        public string Brand { get; set; }

        public decimal Price { get; set; }

        public int Horsepower { get; set; }

        public int Mileage { get; set; }

        [StringLength(100)]
        public string Picture { get; set; }
    }
}