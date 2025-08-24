
namespace BudgetPlanner.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add_planModelToContext : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BudgetPlans",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Date = c.DateTime(nullable: false),
                        DesiredIncome = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DesiredExpense = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UserId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.BudgetPlans");
        }
    }
}
