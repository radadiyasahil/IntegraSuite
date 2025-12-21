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
2. Add additional module prices (if any)
3. Apply billing cycle discounts
4. Apply custom discounts (DiscountAmount/DiscountPercentage)
5. Add setup fees and additional fees
6. Store final amount in Subscription.TotalAmount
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

### 4. **Module Enum (Optional Reference)**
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

