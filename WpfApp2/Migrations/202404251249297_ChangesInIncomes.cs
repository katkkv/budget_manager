namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ChangesInIncomes : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Incomes", "UserId", "dbo.Users");
            DropIndex("dbo.Incomes", new[] { "UserId" });
            AddColumn("dbo.Incomes", "IncomesListId", c => c.Int(nullable: false));
            DropColumn("dbo.Incomes", "Name");
            DropColumn("dbo.Incomes", "UserId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Incomes", "UserId", c => c.Int(nullable: false));
            AddColumn("dbo.Incomes", "Name", c => c.String(nullable: false, maxLength: 24));
            DropColumn("dbo.Incomes", "IncomesListId");
            CreateIndex("dbo.Incomes", "UserId");
            AddForeignKey("dbo.Incomes", "UserId", "dbo.Users", "Id", cascadeDelete: true);
        }
    }
}
