using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Figura20_20_5834255
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["intCategoryID"] = 1;
        }
        protected void libProduct_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}