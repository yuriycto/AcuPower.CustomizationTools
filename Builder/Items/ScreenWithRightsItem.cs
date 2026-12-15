using System;

namespace AcuPower.CustomizationTools.Builder.Items
{
    /// <summary>
    /// Helper for generating ScreenWithRights XML in the data-set format used by Acumatica.
    /// </summary>
    public static class ScreenWithRightsItem
    {
        /// <summary>
        /// Returns a complete ScreenWithRights XML fragment in data-set format.
        /// </summary>
        /// <param name="screenId">Screen ID (e.g. "AW501000").</param>
        /// <param name="title">Display title for the screen.</param>
        /// <param name="url">URL path (e.g. "~/Pages/AW/AW501000.aspx").</param>
        /// <param name="graphType">Optional graph type name for the screen.</param>
        /// <param name="mergeRule">Merge rule for access rights (default "GrantAll").</param>
        /// <param name="nodeId">SiteMap NodeID this grant targets. MUST match the screen's SiteMapNode NodeID
        /// (so the grant lands on the right node). A fresh GUID is generated when omitted.</param>
        /// <param name="selectedUI">"T"=Modern only, "E"=Classic+MUIScreen pin, "D"=Default. Default "E".</param>
        public static string ToXml(string screenId, string title, string url, string graphType = null, string mergeRule = "GrantAll", string nodeId = null, string selectedUI = "E")
        {
            nodeId = string.IsNullOrEmpty(nodeId) ? Guid.NewGuid().ToString("D") : nodeId;

            // PROVEN working form (AcuPowerGPT _project/ScreenWithRights_*.xml): main-table="SiteMap" with a
            // wildcard role grant. The previous main-table="AccessInfo" form NRE'd on import
            // (PX...CstScreenAccessRights.ConfigureExistingRights). The "*" / Accessrights=4 row is what
            // actually GRANTS access (AccessRightsMergeRule="GrantAll" alone does not create a grant row,
            // so a modern screen would 400 -> redirect to home).
            return "<ScreenWithRights AccessRightsMergeRule=\"" + EscapeXml(mergeRule) + "\">" +
                   "<data-set>" +
                   "<relations format-version=\"4\" relations-version=\"20240201\" main-table=\"SiteMap\">" +
                   "<link from=\"RolesInCache (ScreenID)\" to=\"SiteMap (ScreenID)\" />" +
                   "<link from=\"RolesInGraph (ScreenID)\" to=\"SiteMap (ScreenID)\" />" +
                   "<link from=\"RolesInMember (ScreenID)\" to=\"SiteMap (ScreenID)\" />" +
                   "<link from=\"Roles (Rolename, ApplicationName)\" to=\"RolesInCache (Rolename, ApplicationName)\" type=\"FromMaster\" updateable=\"False\" />" +
                   "<link from=\"Roles (Rolename, ApplicationName)\" to=\"RolesInGraph (Rolename, ApplicationName)\" type=\"FromMaster\" updateable=\"False\" />" +
                   "<link from=\"Roles (Rolename, ApplicationName)\" to=\"RolesInMember (Rolename, ApplicationName)\" type=\"FromMaster\" updateable=\"False\" />" +
                   "</relations>" +
                   "<layout>" +
                   "<table name=\"SiteMap\">" +
                   "<table name=\"RolesInCache\" uplink=\"(ScreenID) = (ScreenID)\" />" +
                   "<table name=\"RolesInGraph\" uplink=\"(ScreenID) = (ScreenID)\" />" +
                   "<table name=\"RolesInMember\" uplink=\"(ScreenID) = (ScreenID)\" />" +
                   "</table>" +
                   "<table name=\"Roles\" />" +
                   "</layout>" +
                   "<data>" +
                   "<SiteMap>" +
                   $"<row Title=\"{EscapeXml(title)}\" Url=\"{EscapeXml(url)}\" ScreenID=\"{EscapeXml(screenId)}\" NodeID=\"{nodeId}\" ParentID=\"00000000-0000-0000-0000-000000000000\" SelectedUI=\"{EscapeXml(selectedUI)}\">" +
                   "<RolesInGraph Rolename=\"*\" ApplicationName=\"/\" Accessrights=\"4\" />" +
                   "</row>" +
                   "</SiteMap>" +
                   "</data>" +
                   "</data-set>" +
                   "</ScreenWithRights>";
        }

        private static string EscapeXml(string value)
        {
            if (value == null) return string.Empty;
            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;");
        }
    }
}
