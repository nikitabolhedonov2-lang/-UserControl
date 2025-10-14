using System.Data.Entity;

namespace JIP_Buson_данных_ws_bfl_через_UserControl.FolderforModel
{
    public class ModelDB : DbContext
    {
        public ModelDB() : base("name=ModelDB")
        {
        }

        public virtual DbSet<Table_Motorbike> Table_Motorbike { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}