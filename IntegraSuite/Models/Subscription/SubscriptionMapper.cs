namespace IntegraSuite.Models.Subscription
{
    public static class SubscriptionMapper
    {
        /// <summary>
        /// Converts Subscription entity to SubscriptionResponse (toView)
        /// </summary>
        public static SubscriptionResponse ToView(Subscription subscription)
        {
            if (subscription == null)
                return null;

            return new SubscriptionResponse
            {
                Id = subscription.Id,
                CompanyId = subscription.CompanyId,
                UserId = subscription.UserId,
                PlanType = subscription.PlanType,
                PlanName = subscription.PlanName,
                PlanConfigurationId = subscription.PlanConfigurationId,
                EnabledModuleIds = subscription.EnabledModuleIds ?? new List<string>(),
                MaxDivisions = subscription.MaxDivisions,
                MaxUsers = subscription.MaxUsers,
                BillingCycle = subscription.BillingCycle,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                NextBillingDate = subscription.NextBillingDate,
                AutoRenewal = subscription.AutoRenewal,
                IsTrial = subscription.IsTrial,
                Status = subscription.Status,
                Pricing = subscription.Pricing ?? new PricingInformation(),
                PaymentInfo = subscription.PaymentInfo ?? new PaymentInformation()
            };
        }

        /// <summary>
        /// Converts Subscription entity to SubscriptionListResponse (toView for list)
        /// </summary>
        public static SubscriptionListResponse ToListView(Subscription subscription)
        {
            if (subscription == null)
                return null;

            return new SubscriptionListResponse
            {
                Id = subscription.Id,
                CompanyId = subscription.CompanyId,
                PlanName = subscription.PlanName,
                PlanType = subscription.PlanType,
                Status = subscription.Status,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                MonthlyPrice = subscription.Pricing?.MonthlyPrice ?? 0
            };
        }

        /// <summary>
        /// Converts SubscriptionRequest to Subscription entity (toModel)
        /// </summary>
        public static Subscription ToModel(SubscriptionRequest request, Subscription existingSubscription = null)
        {
            var subscription = existingSubscription ?? new Subscription
            {
                Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
                isActive = true,
                isDeleted = false,
                addedOn = DateTime.Now
            };

            // Update properties from request (only if provided)
            if (!string.IsNullOrEmpty(request.CompanyId))
                subscription.CompanyId = request.CompanyId;
            if (!string.IsNullOrEmpty(request.UserId))
                subscription.UserId = request.UserId;
            if (request.PlanType.HasValue)
                subscription.PlanType = request.PlanType.Value;
            if (!string.IsNullOrEmpty(request.PlanName))
                subscription.PlanName = request.PlanName;
            if (request.PlanConfigurationId != null)
                subscription.PlanConfigurationId = request.PlanConfigurationId;
            if (request.EnabledModuleIds != null)
                subscription.EnabledModuleIds = request.EnabledModuleIds;
            if (request.MaxDivisions.HasValue)
                subscription.MaxDivisions = request.MaxDivisions.Value;
            if (request.MaxUsers.HasValue)
                subscription.MaxUsers = request.MaxUsers.Value;
            if (request.BillingCycle.HasValue)
            {
                subscription.BillingCycle = request.BillingCycle.Value;
                if (subscription.StartDate != default)
                    subscription.NextBillingDate = CalculateNextBillingDate(subscription.StartDate, request.BillingCycle.Value);
            }
            if (request.StartDate.HasValue)
            {
                subscription.StartDate = request.StartDate.Value;
                if (subscription.BillingCycle != default)
                    subscription.NextBillingDate = CalculateNextBillingDate(request.StartDate.Value, subscription.BillingCycle);
            }
            if (request.EndDate.HasValue)
                subscription.EndDate = request.EndDate.Value;
            if (request.AutoRenewal.HasValue)
                subscription.AutoRenewal = request.AutoRenewal.Value;
            if (request.IsTrial.HasValue)
            {
                subscription.IsTrial = request.IsTrial.Value;
                if (request.IsTrial.Value && request.TrialDays.HasValue && subscription.StartDate != default)
                {
                    subscription.TrialStartDate = subscription.StartDate;
                    subscription.TrialEndDate = subscription.StartDate.AddDays(request.TrialDays.Value);
                    subscription.TrialDays = request.TrialDays.Value;
                }
            }
            if (request.Status.HasValue)
                subscription.Status = request.Status.Value;
            if (request.Pricing != null)
                subscription.Pricing = request.Pricing;
            if (request.PaymentInfo != null)
                subscription.PaymentInfo = request.PaymentInfo;
            if (request.Notes != null)
                subscription.Notes = request.Notes;
            if (!string.IsNullOrEmpty(request.CancellationReason))
            {
                subscription.CancellationReason = request.CancellationReason;
                subscription.CancellationDate = DateTime.Now;
            }

            // Set default status for new subscriptions
            if (existingSubscription == null)
            {
                subscription.Status = subscription.IsTrial ? SubscriptionStatus.Trial : SubscriptionStatus.Active;
            }

            // Update modified info for existing subscriptions
            if (existingSubscription != null)
            {
                subscription.modifiedOn = DateTime.Now;
            }

            return subscription;
        }

        private static DateTime CalculateNextBillingDate(DateTime startDate, BillingCycle billingCycle)
        {
            return billingCycle switch
            {
                BillingCycle.Monthly => startDate.AddMonths(1),
                BillingCycle.Quarterly => startDate.AddMonths(3),
                BillingCycle.SemiAnnually => startDate.AddMonths(6),
                BillingCycle.Annually => startDate.AddYears(1),
                _ => startDate.AddMonths(1)
            };
        }
    }
}

