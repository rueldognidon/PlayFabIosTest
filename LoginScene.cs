using Godot;
using PlayFab;
using PlayFab.ClientModels;

public partial class LoginScene : Node2D
{
	[Export] Button LoginButton;
	[Export] ItemList DebugItemList;
	public override void _Ready()
	{
		LoginButton.Pressed += OnLoginButtonPressed;
	}

  private async void OnLoginButtonPressed()
  {
		PlayFabSettings.staticSettings.TitleId = "[PlayFabTitleId]"; // Please change this to your own title ID from PlayFab Game Manager	
    var request = new LoginWithCustomIDRequest()
		{
			CustomId = "CustomId_GodotExample",
			CreateAccount = true
		};

		var result = await PlayFabClientAPI.LoginWithCustomIDAsync(request);
		if (result.Error != null)
		{
			DebugItemList.AddItem("Error logging in/creating account.");
			DebugItemList.AddItem("Error Message: " + result.Error.GenerateErrorReport());
			return;
		}

		DebugItemList.AddItem("Successfully logged in/created account!");
		DebugItemList.AddItem("PlayFabId: " + result.Result.PlayFabId);
  }

}
