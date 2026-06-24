using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class ABOUT : System.Web.UI.Page
{
    SqlConnection cd = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True;User Instance=True");
    SqlConnection c = new SqlConnection(@"Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True;User Instance=True");

   
    string s1 = "", s2 = "";

    int count = 100;
    protected void Page_Load(object sender, EventArgs e)
    {
       // Label2.Text = Session["uname"].ToString();
        c.Open();

        string s11 = "select * from videop ";//where st2='" + gp.ToString() + "' order by bid desc";// where sid='"+Session["sid"].ToString()+"'";// where status='" + dd.ToString() + "'";// where grp='" + DropDownList1.SelectedItem.Text + "'";// order by pid desc";// where au='" + TextBox1.Text + "' ";

        SqlDataAdapter daa = new SqlDataAdapter(s11, c);
        DataSet dss1 = new DataSet();
        daa.Fill(dss1);
        DataList1.DataSource = dss1;
        DataList1.DataBind();
        c.Close();

    }
    protected void Button5_Click(object sender, EventArgs e)
    {
        cd.Open();
        string ss = "select max(vid) from videop";
        SqlCommand cmd1 = new SqlCommand(ss, cd);
        SqlDataReader r = cmd1.ExecuteReader();
        while (r.Read() == true)
        {
            s1 = r[0].ToString();
            if (s1 == "")
            {
                s2 = "VV" + count;
            }
            else
            {
                s2 = s1.Remove(0, 2);
                int i = Convert.ToInt32(s2);
                i++;
                s2 = "VV" + i;
            }

        }
        r.Close();
        cd.Close();
        string hj = "expert123";

        String link = "<embed width = \"200\" height = \"170\" src = \"https://www.youtube.com/embed/" + TextBox17.Text + "\" frameborder=\" 0 \" allowfullscreen></embed>";
        String query = "insert into videop(vid,name,link123,descr,eid) values('" + s2 + "','" + TextBox1.Text + "','" + link + "','" + TextBox16.Text + "','" + Session["poid"].ToString()+ "')";
        String mycon = @"Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\Database.mdf;Integrated Security=True;User Instance=True";
        SqlConnection con = new SqlConnection(mycon);
        con.Open();
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = query;
        cmd.Connection = con;
        cmd.ExecuteNonQuery();
        //Label3.Text = "Video Has Been Saved";
        DataList1.DataBind();
        
        Response.Redirect("expert_view_training.aspx");
    }
    protected void TextBox5_TextChanged(object sender, EventArgs e)
    {

    }
    protected void DataList1_SelectedIndexChanged1(object sender, EventArgs e)
    {

    }
    protected void LinkButton1_Command1(object sender, CommandEventArgs e)
    {
        cd.Open();

        string sdw = "delete from videop where vid='" + e.CommandArgument.ToString() + "'";// and pwd='" + TextBox1.Text + "' ";
        SqlCommand cmdw = new SqlCommand(sdw, cd);
        cmdw.ExecuteNonQuery();

        cd.Close();

        Response.Redirect("admin_add_training.aspx");
    }
    protected void LinkButton1_Click1(object sender, EventArgs e)
    {

    }
}