# Subscription Model Design & Pricing Strategy

## Overview
The subscription model has been designed to support enterprise-level requirements with flexible module management and comprehensive pricing options.

## Key Design Decisions

### 1. **Module Management (Collection-Based Approach)**
Instead of using enums, we use a **Module collection** that allows:
- ✅ Dynamic module addition without code changes
- ✅ Module metadata (name, description, pricing, features)
- ✅ Module dependencies and relationships
- ✅ Easy module activation/deactivation
- ✅ Per-module pricing configuration

**Files:**
- `Models/Module.cs` - Module entity
- `Subscription.EnabledModuleIds` - Stores Module ObjectIds
- `Subscription.EnabledModuleCodes` - Quick lookup without joins

### 2. **Pricing Strategy**

#### Option 1: Plan-Based Pricing (Recommended)
Store pricing in `SubscriptionPlanConfiguration`:
- **BasePrice**: Monthly base price for the plan
- **IncludedModuleIds**: Modules included in the plan
- **ModulePricing**: Additional module pricing if charged separately
- **BillingCycleDiscounts**: Discounts for annual/quarterly billing

#### Option 2: Subscription-Level Pricing
Store calculated pricing directly in `Subscription`:
- **MonthlyPrice**: Current subscription monthly price
- **AnnualPrice**: Calculated annual price
- **TotalAmount**: Total amount paid/charged
- **AdditionalModulePricing**: Per-module pricing overrides

#### Pricing Calculation Flow:
```
1. Start with BasePrice from SubscriptionPlanConfiguration
2. Add additional module prices from ModulePricing dictionary (if customer purchases extra modules)
   - For each additional module: Total += ModulePricing[moduleId]
3. Calculate billing cycle price: Price = Price × (1 - BillingCycleDiscounts[billingCycle] / 100)
   - Example: Monthly=0%, Quarterly=10%, Annually=20% discount
4. Apply custom discounts (DiscountAmount/DiscountPercentage) if any
5. Add setup fees and additional fees
6. Store final amount in Subscription.Pricing.TotalAmount
```

### 3. **Where to Store Pricing**

**Recommended Approach:**
- **SubscriptionPlanConfiguration**: Store template/standard pricing
- **Subscription**: Store actual calculated pricing for the subscription
- This allows:
  - Price history (if plan prices change, existing subscriptions keep their prices)
  - Custom pricing per customer
  - Promotional pricing
  - Price overrides

### 4. **Module Pricing Dictionary (`ModulePricing`)**

**Location:** `SubscriptionPlanConfiguration.ModulePricing`

**Type:** `Dictionary<string, decimal>` - Maps Module ID → Price

**Purpose:** Stores the price for each module when purchased separately (as an add-on beyond what's included in the plan).

**When to Use:**
- ✅ When customers can purchase additional modules beyond the plan's included modules
- ✅ When you want to charge extra for premium/add-on modules
- ✅ When different modules have different pricing

**When NOT to Use:**
- ❌ If all modules are always included in the plan price (no extra cost)
- ❌ If modules are binary (either included for free or not available)

**Example Scenario:**
```
Basic Plan: $100/month
- IncludedModuleIds: ["Users", "Products", "Sales"] (free with plan)

Customer wants to add "Payroll" module:
- ModulePricing["PayrollModuleId"] = $50.00
- Total Price = $100 (base) + $50 (Payroll) = $150/month
```

**Calculation:**
```
Total Subscription Price = BasePrice + Sum of ModulePricing[moduleId] for additional modules
```

---

### 5. **Billing Cycle Discounts Dictionary (`BillingCycleDiscounts`)**

**Location:** `SubscriptionPlanConfiguration.BillingCycleDiscounts`

**Type:** `Dictionary<BillingCycle, decimal>` - Maps BillingCycle → Discount Percentage

**Purpose:** Stores discount percentages for different billing cycles to incentivize longer commitments (e.g., annual billing gets 20% discount).

**When to Use:**
- ✅ When offering discounts for longer billing commitments
- ✅ To incentivize annual/quarterly payments over monthly
- ✅ To implement tiered pricing based on payment frequency

**When NOT to Use:**
- ❌ If all billing cycles cost the same (no discounts)
- ❌ If pricing is fixed regardless of billing frequency

**Example Scenario:**
```
Monthly billing: $100/month (0% discount)
Quarterly billing: $270 for 3 months (10% discount = $90/month)
Annual billing: $960 for 12 months (20% discount = $80/month)

BillingCycleDiscounts would be:
- BillingCycle.Monthly = 0.00 (0% discount)
- BillingCycle.Quarterly = 10.00 (10% discount)
- BillingCycle.Annually = 20.00 (20% discount)
```

**Calculation:**
```
Discounted Price = BasePrice × (1 - BillingCycleDiscounts[billingCycle] / 100)
Example: $100 × (1 - 20/100) = $80/month for annual billing
```

---

### 6. **Module Enum (Optional Reference)**
The `ModuleType` enum is kept for:
- Code references and type safety
- Initial data seeding
- API documentation
- But actual subscriptions use Module IDs from the collection

## Benefits of This Design

1. **Scalability**: Add new modules without code deployment
2. **Flexibility**: Custom pricing per subscription
3. **Maintainability**: Centralized module management
4. **Performance**: ModuleCodes for quick lookups
5. **Business Logic**: Dependencies, features, and metadata in database

## Usage Example

```csharp
// Create a subscription
var subscription = new Subscription
{
    CompanyName = "Acme Corp",
    PlanType = SubscriptionPlan.Enterprise,
    EnabledModuleIds = new List<string> 
    { 
        moduleId1, moduleId2, moduleId3 
    },
    EnabledModuleCodes = new List<string> 
    { 
        "USERS", "PRODUCTS", "SALES" 
    },
    MonthlyPrice = 999.00m,
    Currency = "USD",
    BillingCycle = BillingCycle.Monthly,
    Status = SubscriptionStatus.Active
};

// Fetch enabled modules
var enabledModules = await db.Module
    .Find(m => subscription.EnabledModuleIds.Contains(m.Id))
    .ToListAsync();
```

## Database Collections

1. **Subscription** - Customer subscriptions
2. **Module** - Available modules (dynamic)
3. **SubscriptionPlanConfiguration** - Plan templates and pricing

## Future Enhancements

- Module versioning
- Module bundles/packages
- Usage-based pricing
- Multi-currency support
- Tax calculation
- Prorated billing
- Upgrade/downgrade handling

