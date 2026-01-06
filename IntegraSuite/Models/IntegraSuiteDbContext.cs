using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using IntegraSuite.Models.Core;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Procurement;
using IntegraSuite.Models.Inventory;
using IntegraSuite.Models.Sales;
using IntegraSuite.Models.HR;
using IntegraSuite.Models.Subscription;
using IntegraSuite.Models.Finance;
using IntegraSuite.Models.Workflow;
using IntegraSuite.Models.Document;
using IntegraSuite.Models.System;
using IntegraSuite.Models.Production;
using IntegraSuite.Models.CRM;
using IntegraSuite.Models.Project;

namespace IntegraSuite.Models
{
    public class IntegraSuiteDbContext
    {
        public IntegraSuiteDbContext(IConfiguration configuration)
        {
            // Read MongoDB connection string from configuration
            var connectionString = configuration["MongoDB:ConnectionString"] ?? "mongodb://localhost:27017";
            var databaseName = configuration["MongoDB:DatabaseName"] ?? "IntegraSuite";
            
            var client = new MongoClient(connectionString);
            var db = client.GetDatabase(databaseName);

            // Global collections (created by software owner, same for all tenants)
            Module = db.GetCollection<Module>("Module");
            SubscriptionPlanConfiguration = db.GetCollection<SubscriptionPlanConfiguration>("SubscriptionPlanConfiguration");
            Period = db.GetCollection<Period>("Period"); // Period templates (owner creates, all companies use)

            // Tenant-specific collections (each customer/company has their own data)
            Company = db.GetCollection<Company>("Company");
            Subscription = db.GetCollection<Subscription.Subscription>("Subscription"); // Each customer has their own subscription
            User = db.GetCollection<User>("User");
            Division = db.GetCollection<Division>("Division");
            
            // Master Data Collections (Company and Period specific)
            Category = db.GetCollection<Category>("Category");
            Unit = db.GetCollection<Unit>("Unit");
           
            Product = db.GetCollection<Product>("Product");
            Supplier = db.GetCollection<Supplier>("Supplier");
            Customer = db.GetCollection<Customer>("Customer");
            Department = db.GetCollection<Department>("Department");
            Employee = db.GetCollection<Employee>("Employee");
            Tax = db.GetCollection<Tax>("Tax");
            
            // Procurement & Inventory Collections
            PurchaseOrder = db.GetCollection<PurchaseOrder>("PurchaseOrder");
            GoodsReceiptNote = db.GetCollection<GoodsReceiptNote>("GoodsReceiptNote");
            SupplierBill = db.GetCollection<SupplierBill>("SupplierBill");
            StockLedger = db.GetCollection<StockLedger>("StockLedger");
            StockTransfer = db.GetCollection<StockTransfer>("StockTransfer");
            StockAdjustment = db.GetCollection<StockAdjustment>("StockAdjustment");
            
            // Sales & Distribution Collections
            SalesOrder = db.GetCollection<SalesOrder>("SalesOrder");
            PaymentCollection = db.GetCollection<PaymentCollection>("PaymentCollection");
            CustomerReturn = db.GetCollection<CustomerReturn>("CustomerReturn");
            
            // HR & Payroll Collections
            Attendance = db.GetCollection<Attendance>("Attendance");
            LeaveRequest = db.GetCollection<LeaveRequest>("LeaveRequest");
            Payroll = db.GetCollection<Payroll>("Payroll");
            EmployeeKPI = db.GetCollection<EmployeeKPI>("EmployeeKPI");
            
            // Finance & Accounting Collections
            ChartOfAccount = db.GetCollection<ChartOfAccount>("ChartOfAccount");
            VoucherEntry = db.GetCollection<VoucherEntry>("VoucherEntry");
            Ledger = db.GetCollection<Ledger>("Ledger");
            BankCashRegister = db.GetCollection<BankCashRegister>("BankCashRegister");
            
            // Workflow & Automation Collections
            ApprovalWorkflow = db.GetCollection<ApprovalWorkflow>("ApprovalWorkflow");
            WorkflowInstance = db.GetCollection<WorkflowInstance>("WorkflowInstance");
            Notification = db.GetCollection<Notification>("Notification");
            
            // Document Management Collections
            Document = db.GetCollection<Document.Document>("Document");
            
            // System Utility Collections
            AuditLog = db.GetCollection<AuditLog>("AuditLog");
            ActivityLog = db.GetCollection<ActivityLog>("ActivityLog");
            
            // Production Collections
            ProductionOrder = db.GetCollection<ProductionOrder>("ProductionOrder");
            BillOfMaterials = db.GetCollection<BillOfMaterials>("BillOfMaterials");
            MaterialConsumption = db.GetCollection<MaterialConsumption>("MaterialConsumption");
            
            // CRM Collections
            Lead = db.GetCollection<Lead>("Lead");
            Ticket = db.GetCollection<Ticket>("Ticket");
            CRMActivity = db.GetCollection<CRMActivity>("CRMActivity");
            
            // Project Collections
            Project = db.GetCollection<Project.Project>("Project");
            ProjectCost = db.GetCollection<ProjectCost>("ProjectCost");
        }
        
        // Global collections (created by software owner, same for all tenants)
        public readonly IMongoCollection<Module> Module;
        public readonly IMongoCollection<SubscriptionPlanConfiguration> SubscriptionPlanConfiguration; // Plan templates (owner manages)
        public readonly IMongoCollection<Period> Period; // Period templates (owner creates, all companies use)

        // Tenant-specific collections (each company/customer has their own data)
        public readonly IMongoCollection<Company> Company;
        public readonly IMongoCollection<Subscription.Subscription> Subscription; // Each customer creates their own subscription
        public readonly IMongoCollection<User> User;
        public readonly IMongoCollection<Division> Division;
        
        // Master Data Collections (Company and Period specific)
        public readonly IMongoCollection<Category> Category;
        public readonly IMongoCollection<Unit> Unit;
        public readonly IMongoCollection<Product> Product;
        public readonly IMongoCollection<Supplier> Supplier;
        public readonly IMongoCollection<Customer> Customer;
        public readonly IMongoCollection<Department> Department;
        public readonly IMongoCollection<Employee> Employee;
        public readonly IMongoCollection<Tax> Tax;
        
        // Procurement & Inventory Collections
        public readonly IMongoCollection<PurchaseOrder> PurchaseOrder;
        public readonly IMongoCollection<GoodsReceiptNote> GoodsReceiptNote;
        public readonly IMongoCollection<SupplierBill> SupplierBill;
        public readonly IMongoCollection<StockLedger> StockLedger;
        public readonly IMongoCollection<StockTransfer> StockTransfer;
        public readonly IMongoCollection<StockAdjustment> StockAdjustment;
        
        // Sales & Distribution Collections
        public readonly IMongoCollection<SalesOrder> SalesOrder;
        public readonly IMongoCollection<PaymentCollection> PaymentCollection;
        public readonly IMongoCollection<CustomerReturn> CustomerReturn;
        
        // HR & Payroll Collections
        public readonly IMongoCollection<Attendance> Attendance;
        public readonly IMongoCollection<LeaveRequest> LeaveRequest;
        public readonly IMongoCollection<Payroll> Payroll;
        public readonly IMongoCollection<EmployeeKPI> EmployeeKPI;
        
        // Finance & Accounting Collections
        public readonly IMongoCollection<ChartOfAccount> ChartOfAccount;
        public readonly IMongoCollection<VoucherEntry> VoucherEntry;
        public readonly IMongoCollection<Ledger> Ledger;
        public readonly IMongoCollection<BankCashRegister> BankCashRegister;
        
        // Workflow & Automation Collections
        public readonly IMongoCollection<ApprovalWorkflow> ApprovalWorkflow;
        public readonly IMongoCollection<WorkflowInstance> WorkflowInstance;
        public readonly IMongoCollection<Notification> Notification;
        
        // Document Management Collections
        public readonly IMongoCollection<Document.Document> Document;
        
        // System Utility Collections
        public readonly IMongoCollection<AuditLog> AuditLog;
        public readonly IMongoCollection<ActivityLog> ActivityLog;
        
        // Production Collections
        public readonly IMongoCollection<ProductionOrder> ProductionOrder;
        public readonly IMongoCollection<BillOfMaterials> BillOfMaterials;
        public readonly IMongoCollection<MaterialConsumption> MaterialConsumption;
        
        // CRM Collections
        public readonly IMongoCollection<Lead> Lead;
        public readonly IMongoCollection<Ticket> Ticket;
        public readonly IMongoCollection<CRMActivity> CRMActivity;
        
        // Project Collections
        public readonly IMongoCollection<Project.Project> Project;
        public readonly IMongoCollection<ProjectCost> ProjectCost;
    }
}
