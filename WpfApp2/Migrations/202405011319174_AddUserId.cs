namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Incomes", "CategoryId", c => c.Int(nullable: false));
            AddColumn("dbo.Items", "UserId", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Items", "UserId");
            DropColumn("dbo.Incomes", "CategoryId");
        }
    }
}
