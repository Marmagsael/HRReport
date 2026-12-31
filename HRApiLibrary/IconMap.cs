namespace HRApiLibrary.Utils;

public static class IconMap
{
    static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        ["account_tree"] = "diagram-project", ["apparel"] = "shirt", ["assignment"] = "clipboard-list",
        ["assignment_add"] = "clipboard-list", ["assignment_ind"] = "id-card-clip", ["assignment_return"] = "rotate-left",
        ["badge"] = "id-badge", ["business"] = "building", ["cached"] = "arrows-rotate", ["construction"] = "helmet-safety",
        ["contact_mail"] = "address-card", ["contract_delete"] = "file-circle-xmark", ["corporate_fare"] = "building",
        ["credit_card_off"] = "ban", ["description"] = "file-lines", ["event_available"] = "calendar-check",
        ["event_busy"] = "calendar-xmark", ["fact_check"] = "clipboard-check", ["family_restroom"] = "people-roof",
        ["flight_takeoff"] = "plane-departure", ["folder_shared"] = "folder-open", ["gavel"] = "gavel",
        ["gps_fixed"] = "location-crosshairs", ["group_add"] = "user-plus", ["group_remove"] = "user-minus",
        ["groups"] = "users", ["health_and_safety"] = "shield-heart", ["history"] = "clock-rotate-left",
        ["how_to_reg"] = "user-check", ["inventory_2"] = "boxes-stacked", ["local_police"] = "shield-halved",
        ["location_city"] = "city", ["location_on"] = "location-dot", ["manage_accounts"] = "user-gear",
        ["map"] = "map", ["pending_actions"] = "hourglass-half", ["person_add"] = "user-plus", ["person_off"] = "user-slash",
        ["productivity"] = "chart-line", ["receipt_long"] = "receipt", ["refresh"] = "rotate", ["report_problem"] = "triangle-exclamation",
        ["rocket_launch"] = "rocket", ["rule"] = "list-check", ["segment"] = "bars-staggered", ["settings"] = "gear",
        ["settings_accessibility"] = "universal-access", ["shield"] = "shield", ["summarize"] = "file-lines", ["task"] = "square-check",
        ["timeline"] = "timeline", ["transfer_within_a_station"] = "right-left", ["verified"] = "circle-check",
        ["warehouse"] = "warehouse", ["work"] = "briefcase", ["add_card"] = "credit-card", ["calendar_month"] = "calendar-days",
        ["camera_front"] = "camera", ["chevron_right"] = "chevron-right", ["edit_note"] = "pen-to-square", ["event"] = "calendar",
        ["event_note"] = "calendar-day", ["face"] = "face-smile", ["lock"] = "lock", ["logout"] = "right-from-bracket",
        ["manage_history"] = "clock-rotate-left", ["near_me"] = "location-arrow", ["payments"] = "money-bill-wave",
        ["remove_circle_outline"] = "circle-minus", ["schedule"] = "clock", ["more_time"] = "clock", ["edit_calendar"] = "calendar-plus",
        ["report"] = "circle-exclamation", ["list_alt_check"] = "list-check", ["price_change"] = "tags", ["grade"] = "star",
        ["group_off"] = "users-slash", ["category"] = "shapes", ["label"] = "tag", ["style"] = "palette", ["factory"] = "industry",
        ["devices"] = "laptop", ["build_circle"] = "screwdriver-wrench", ["toggle_on"] = "toggle-on",
        ["group"] = "users", ["military_tech"] = "medal", ["account_balance"] = "landmark", ["list_alt"] = "table-list",
        ["functions"] = "square-root-variable", ["calculate"] = "calculator", ["redeem"] = "gift", ["savings"] = "piggy-bank",
        ["money_off"] = "hand-holding-dollar", ["output"] = "circle-minus", ["credit_score"] = "credit-card", ["account_balance_wallet"] = "wallet",
        ["local_hospital"] = "hospital", ["database_upload"] = "upload", ["do_not_disturb_on"] = "circle-minus", ["notifications"] = "bell",
        ["table_view"] = "table", ["upload_file"] = "file-arrow-up", ["request_quote"] = "file-invoice-dollar", ["sync_alt"] = "right-left",
        ["home"] = "house", ["home_work"] = "house-chimney", ["warning_amber"] = "triangle-exclamation", ["verified_user"] = "user-shield",
        ["other_admission"] = "folder-plus", ["elderly"] = "person-cane", ["diversity_3"] = "people-group", ["work_history"] = "business-time",
        ["today"] = "calendar-day", ["date_range"] = "calendar-week", ["hourglass_top"] = "hourglass-start", ["celebration"] = "champagne-glasses",
        ["admin_panel_settings"] = "user-shield", ["alarm_add"] = "stopwatch", ["directions_walk"] = "person-walking", ["fingerprint"] = "fingerprint",
        ["supervisor_account"] = "user-group",
    };

    public static string? Fa(string? name)
    {
        var n = name?.Trim();
        if (string.IsNullOrEmpty(n)) return null;
        if (n == "fa-solid fa-serve") return "fa-solid fa-server";
        if (n.StartsWith("fa", StringComparison.OrdinalIgnoreCase) && n.Contains("fa-")) return null;
        return Map.TryGetValue(n, out var fa) ? $"fa-solid fa-{fa}" : null;
    }

    public static string Css(string? name)
    {
        var n = name?.Trim();
        if (!string.IsNullOrEmpty(n) && n.StartsWith("fa", StringComparison.OrdinalIgnoreCase) && n.Contains("fa-"))
            return (n.Contains(' ') ? n : "fa-solid " + n) + " ic-fa";
        return (Fa(n) ?? "fa-solid fa-circle") + " ic-fa";
    }

    public static IEnumerable<string> Names => Map.Keys;
}
