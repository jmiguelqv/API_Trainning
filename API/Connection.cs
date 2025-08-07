using System;
using Hyland.Unity;

namespace UnityAPI
{
    public class Connection
    {
		string g_datasource = "OnBase";
		string g_url = "http://demo/AppServer/Service.asmx";

		public Hyland.Unity.Application Connect(string username, string password)
		{
			try
			{
                OnBaseAuthenticationProperties authProps = Hyland.Unity.Application.CreateOnBaseAuthenticationProperties
					(g_url, username, password, g_datasource);
                Hyland.Unity.Application app = Hyland.Unity.Application.Connect(authProps);
                return app;
			}
			catch (InvalidLoginException ex)
			{
				throw new Exception("The credentials entered are invalid.", ex);
			}
			catch (AuthenticationFailedException ex)
			{
				throw new Exception("Authentication failed.", ex);
			}
			catch (MaxConcurrentLicensesException ex)
			{
				throw new Exception("All licenses are currently in use, please try again later.", ex);
			}
			catch (NamedLicenseNotAvailableException ex)
			{
				throw new Exception("Your license is not availble, please insure you are logged out of other OnBase clients.", ex);
			}
			catch (SystemLockedOutException ex)
			{
				throw new Exception("The system is currently locked, please try back later.", ex);
			}
			catch (UnityAPIException ex)
			{
				throw new Exception("There was an unhandled exception with the Unity API.", ex);
			}
			catch (Exception ex)
			{
				throw new Exception("There was an unhandled exception.", ex);
			}
		}

		public void Disconnect(Hyland.Unity.Application app)
		{
            app.Diagnostics.Write("");
			if(app != null)
			{
				app.Disconnect();
			}
		}
    }
}
