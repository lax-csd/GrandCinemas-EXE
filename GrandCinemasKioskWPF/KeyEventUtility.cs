using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Input;

namespace GrandCinemasKioskWPF;

public static class KeyEventUtility
{
	public enum MapType : uint
	{
		MAPVK_VK_TO_VSC,
		MAPVK_VSC_TO_VK,
		MAPVK_VK_TO_CHAR,
		MAPVK_VSC_TO_VK_EX
	}

	[DllImport("user32.dll")]
	public static extern int ToUnicode(uint wVirtKey, uint wScanCode, byte[] lpKeyState, [Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder pwszBuff, int cchBuff, uint wFlags);

	[DllImport("user32.dll")]
	public static extern bool GetKeyboardState(byte[] lpKeyState);

	[DllImport("user32.dll")]
	public static extern uint MapVirtualKey(uint uCode, MapType uMapType);

	public static string GetCharFromKey(Key key)
	{
		char c = ' ';
		int num = KeyInterop.VirtualKeyFromKey(key);
		byte[] lpKeyState = new byte[256];
		GetKeyboardState(lpKeyState);
		uint wScanCode = MapVirtualKey((uint)num, MapType.MAPVK_VK_TO_VSC);
		StringBuilder stringBuilder = new StringBuilder(2);
		switch (ToUnicode((uint)num, wScanCode, lpKeyState, stringBuilder, stringBuilder.Capacity, 0u))
		{
		case 1:
			c = stringBuilder[0];
			break;
		default:
			c = stringBuilder[0];
			break;
		case -1:
		case 0:
			break;
		}
		return c.ToString();
	}
}
