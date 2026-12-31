using Vintagestory.API.Client;
using Vintagestory.API.Common;
using System.Threading.Tasks;

namespace src;

public class VS_AutoHUDModSystem : ModSystem
{

    public override void StartClientSide(ICoreClientAPI api)
    {
		PrintGUI(api);
		HideStats(GetStatBar(api));

		api.Gui.OpenLink("https://www.youtube.com/watch?v=Aq5WXmQQooo");
        base.StartClientSide(api);
    }

	readonly string statBar = "HudHotbar";
	public GuiDialog GetStatBar(ICoreClientAPI api)
	{
		for(int i = 0; i < api.Gui.LoadedGuis.Count; i++)
		{
			if (api.Gui.LoadedGuis[i].DebugName == statBar)
			{
				return api.Gui.LoadedGuis[i];
			}
		}
		return null;
	}

	public void HideStats(GuiDialog statBar)
	{
		statBar.ClearComposers();
		statBar.Dispose();
		statBar.Toggle();
		statBar.TryClose();
	}
	
	public void ShowStats(GuiDialog statBar)
	{
		statBar.TryOpen();
	}

	public async void FadeInHotBar()
	{
		FadeHotBar(0, 100, 5.0f);
	}

	public async void FadeOutHotBar()
	{
		FadeHotBar(100, 0, 5.0f);
	}

	readonly int ITERATIONS = 100;
	public async void FadeHotBar(float _start, float _end, float _time)
	{
		int time = (int)(_time * 1000.0f);

		float amt = (_end - _start) / ITERATIONS;
		float finalAmt = _start;
		for(int i = 0; i < ITERATIONS; i++)
		{
			finalAmt += amt;
			await Task.Delay(time / ITERATIONS);
		}
	}

	public async void PrintGUI(ICoreClientAPI api)
	{
		for(int i = 0; i < api.Gui.OpenedGuis.Count; i++)
		{
				await Task.Delay(2000);
				api.SendChatMessage(api.Gui.OpenedGuis[i].DebugName);
		}
	}

	public bool IsSubmerged(ICoreClientAPI api)
	{
		if (true)
		{
			api.World.Player.WorldData.EntityPlayer.OnCollideWithLiquid();
			api.SendChatMessage("User is submerged.");
			return true;
		}
	}
}
