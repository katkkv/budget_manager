namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ValidData : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Incomes", "Description", c => c.String(maxLength: 250));
            AlterColumn("dbo.Items", "Description", c => c.String(maxLength: 250));
            AlterColumn("dbo.Users", "Password", c => c.String(nullable: false, maxLength: 12));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Users", "Password", c => c.String(nullable: false));
            AlterColumn("dbo.Items", "Description", c => c.String());
            AlterColumn("dbo.Incomes", "Description", c => c.String());
        }
    }
}
