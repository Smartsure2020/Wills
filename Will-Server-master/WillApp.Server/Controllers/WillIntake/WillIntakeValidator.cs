namespace WillApp.Server.Controllers.WillIntake;

/// <summary>
/// Pure, side-effect-free validation rules for the will-intake workflow. Kept separate from the
/// controller so the mandatory-field rules for "ready for review" / "submit" can be unit tested
/// directly without spinning up HTTP or a database.
/// </summary>
public static class WillIntakeValidator
{
    private const string Burial = "Burial";
    private const string Cremation = "Cremation";

    /// <summary>
    /// Draft saves intentionally accept incomplete data. The only structural rule is that, if a
    /// country was supplied, it must be a positive id (existence against the lookup table is
    /// checked separately by the controller, since that requires database access).
    /// </summary>
    public static List<string> ValidateDraft(WillIntakeCreateRequest request)
    {
        var errors = new List<string>();

        if (request.CountryId < 0)
        {
            errors.Add("CountryId must not be negative.");
        }

        return errors;
    }

    /// <summary>
    /// Full mandatory-field validation required before a will intake can be submitted.
    /// </summary>
    public static List<string> ValidateForSubmission(WillIntakeCreateRequest request)
    {
        var errors = new List<string>();

        ValidateCustomer(request, errors);
        ValidateNextOfKin(request.NextOfKin, errors);
        ValidateWishes(request.Wishes, errors);
        ValidateOrganDonor(request, errors);
        ValidateExecutor(request, errors);
        ValidateSpouse(request.Spouse, errors);
        ValidateChildren(request.Children, errors);

        return errors;
    }

    private static void ValidateCustomer(WillIntakeCreateRequest request, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(request.IDNumber)) errors.Add("IDNumber is required.");
        if (request.DateOfBirth is null) errors.Add("DateOfBirth is required.");
        if (string.IsNullOrWhiteSpace(request.Title)) errors.Add("Title is required.");
        if (string.IsNullOrWhiteSpace(request.Initial)) errors.Add("Initial is required.");
        if (string.IsNullOrWhiteSpace(request.FirstName)) errors.Add("FirstName is required.");
        if (string.IsNullOrWhiteSpace(request.LastName)) errors.Add("LastName is required.");
        if (string.IsNullOrWhiteSpace(request.ContactNumber)) errors.Add("ContactNumber is required.");
        if (string.IsNullOrWhiteSpace(request.Email)) errors.Add("Email is required.");
        if (request.CountryId <= 0) errors.Add("CountryId is required.");
        if (string.IsNullOrWhiteSpace(request.Language)) errors.Add("Language is required.");
    }

    private static void ValidateNextOfKin(NextOfKinRequest? nextOfKin, List<string> errors)
    {
        if (nextOfKin is null)
        {
            errors.Add("NextOfKin is required.");
            return;
        }

        if (string.IsNullOrWhiteSpace(nextOfKin.Name)) errors.Add("NextOfKin.Name is required.");
        if (string.IsNullOrWhiteSpace(nextOfKin.CellNumber)) errors.Add("NextOfKin.CellNumber is required.");
        if (string.IsNullOrWhiteSpace(nextOfKin.EmailAddress)) errors.Add("NextOfKin.EmailAddress is required.");
        if (string.IsNullOrWhiteSpace(nextOfKin.Relationship)) errors.Add("NextOfKin.Relationship is required.");
    }

    private static void ValidateWishes(CustomerWishesRequest? wishes, List<string> errors)
    {
        if (wishes is null)
        {
            errors.Add("Wishes is required.");
            return;
        }

        // Exactly one of Burial / Cremation, never both, never neither.
        var isBurial = string.Equals(wishes.FuneralMethod, Burial, StringComparison.Ordinal);
        var isCremation = string.Equals(wishes.FuneralMethod, Cremation, StringComparison.Ordinal);

        if (!isBurial && !isCremation)
        {
            errors.Add("Wishes.FuneralMethod must be exactly 'Burial' or 'Cremation'.");
        }

        // LivingWill and Memorial are independent booleans - no cross-validation required,
        // they are always valid regardless of each other's value.
    }

    private static void ValidateOrganDonor(WillIntakeCreateRequest request, List<string> errors)
    {
        // Both must be explicitly set - no inference from one to the other.
        if (request.RegisteredDonor is null) errors.Add("RegisteredDonor must be explicitly set (true or false).");
        if (request.WillDonate is null) errors.Add("WillDonate must be explicitly set (true or false).");
    }

    private static void ValidateExecutor(WillIntakeCreateRequest request, List<string> errors)
    {
        if (request.ElevateExecutorNominated is null) errors.Add("ElevateExecutorNominated is required.");
        if (request.OtherExecutorNominated is null)
        {
            errors.Add("OtherExecutorNominated is required.");
            return;
        }

        if (request.OtherExecutorNominated == true)
        {
            if (string.IsNullOrWhiteSpace(request.OtherExecutorName)) errors.Add("OtherExecutorName is required when OtherExecutorNominated is true.");
            if (string.IsNullOrWhiteSpace(request.OtherExecutorRelationship)) errors.Add("OtherExecutorRelationship is required when OtherExecutorNominated is true.");
        }
    }

    private static void ValidateSpouse(SpouseRequest? spouse, List<string> errors)
    {
        if (spouse is null)
        {
            return;
        }

        if (IsEmptyShell(spouse))
        {
            errors.Add("Spouse cannot be an empty shell - remove it entirely or complete all mandatory fields.");
            return;
        }

        if (string.IsNullOrWhiteSpace(spouse.Title)) errors.Add("Spouse.Title is required.");
        if (string.IsNullOrWhiteSpace(spouse.Initial)) errors.Add("Spouse.Initial is required.");
        if (string.IsNullOrWhiteSpace(spouse.FirstName)) errors.Add("Spouse.FirstName is required.");
        if (string.IsNullOrWhiteSpace(spouse.LastName)) errors.Add("Spouse.LastName is required.");
        if (string.IsNullOrWhiteSpace(spouse.ContactNumber)) errors.Add("Spouse.ContactNumber is required.");
        if (string.IsNullOrWhiteSpace(spouse.Email)) errors.Add("Spouse.Email is required.");
        if (spouse.DateOfBirth is null) errors.Add("Spouse.DateOfBirth is required.");
        if (string.IsNullOrWhiteSpace(spouse.IDNumber)) errors.Add("Spouse.IDNumber is required.");
        // MaidenName is always optional.
    }

    private static bool IsEmptyShell(SpouseRequest spouse)
        => string.IsNullOrWhiteSpace(spouse.Title)
            && string.IsNullOrWhiteSpace(spouse.Initial)
            && string.IsNullOrWhiteSpace(spouse.FirstName)
            && string.IsNullOrWhiteSpace(spouse.LastName)
            && string.IsNullOrWhiteSpace(spouse.MaidenName)
            && string.IsNullOrWhiteSpace(spouse.ContactNumber)
            && string.IsNullOrWhiteSpace(spouse.Email)
            && string.IsNullOrWhiteSpace(spouse.IDNumber)
            && spouse.DateOfBirth is null;

    private static void ValidateChildren(List<ChildRequest> children, List<string> errors)
    {
        for (var i = 0; i < children.Count; i++)
        {
            var child = children[i];
            var label = $"Children[{i}]";

            if (IsEmptyShell(child))
            {
                errors.Add($"{label} cannot be an empty shell - remove it entirely or complete all mandatory fields.");
                continue;
            }

            if (child.DateOfBirth is null) errors.Add($"{label}.DateOfBirth is required.");
            if (string.IsNullOrWhiteSpace(child.Title)) errors.Add($"{label}.Title is required.");
            if (string.IsNullOrWhiteSpace(child.Initial)) errors.Add($"{label}.Initial is required.");
            if (string.IsNullOrWhiteSpace(child.FirstName)) errors.Add($"{label}.FirstName is required.");
            if (string.IsNullOrWhiteSpace(child.LastName)) errors.Add($"{label}.LastName is required.");
            // MaidenName is always optional.
        }
    }

    private static bool IsEmptyShell(ChildRequest child)
        => string.IsNullOrWhiteSpace(child.Title)
            && string.IsNullOrWhiteSpace(child.Initial)
            && string.IsNullOrWhiteSpace(child.FirstName)
            && string.IsNullOrWhiteSpace(child.LastName)
            && string.IsNullOrWhiteSpace(child.MaidenName)
            && child.DateOfBirth is null;
}
