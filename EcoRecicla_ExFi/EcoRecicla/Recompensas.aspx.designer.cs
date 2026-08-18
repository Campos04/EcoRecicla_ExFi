namespace EcoRecicla
{
    public partial class RewardsPage
    {
        protected global::System.Web.UI.WebControls.Panel pnlMessage;
        protected global::System.Web.UI.WebControls.Label lblMessage;
        protected global::System.Web.UI.WebControls.HiddenField hfRewardId;
        protected global::System.Web.UI.WebControls.TextBox txtName;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valName;
        protected global::System.Web.UI.WebControls.TextBox txtDescription;
        protected global::System.Web.UI.WebControls.TextBox txtRequiredPoints;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valRequiredPoints;
        protected global::System.Web.UI.WebControls.TextBox txtStock;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valStock;
        protected global::System.Web.UI.WebControls.CheckBox chkActive;
        protected global::System.Web.UI.WebControls.Button btnSave;
        protected global::System.Web.UI.WebControls.Button btnCancel;
        protected global::System.Web.UI.WebControls.DropDownList ddlRedeemUser;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valRedeemUser;
        protected global::System.Web.UI.WebControls.Label lblAvailablePoints;
        protected global::System.Web.UI.WebControls.DropDownList ddlReward;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator valRedeemReward;
        protected global::System.Web.UI.WebControls.Button btnRedeem;
        protected global::System.Web.UI.WebControls.Repeater rptRewards;
        protected global::System.Web.UI.WebControls.PlaceHolder phRewardsEmpty;
        protected global::System.Web.UI.WebControls.Repeater rptRedemptions;
        protected global::System.Web.UI.WebControls.PlaceHolder phRedemptionsEmpty;
    }
}
