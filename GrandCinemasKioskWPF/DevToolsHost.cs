using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace GrandCinemasKioskWPF;

// A native child window inside the WPF window. CEF creates the DevTools window as a child of it, so DevTools
// is shown docked inside the kiosk EXE instead of as a separate Chromium popup window.
public class DevToolsHost : HwndHost
{
	private const int WS_CHILD = 0x40000000;
	private const int WS_VISIBLE = 0x10000000;
	private const int WS_CLIPCHILDREN = 0x02000000;
	private const int WS_CLIPSIBLINGS = 0x04000000;
	private const int WM_SIZE = 0x0005;
	private const uint GW_CHILD = 5;
	private const uint SWP_NOZORDER = 0x0004;
	private const uint SWP_NOACTIVATE = 0x0010;

	private IntPtr _hwnd = IntPtr.Zero;

	public IntPtr HostHandle => _hwnd;

	protected override HandleRef BuildWindowCore(HandleRef hwndParent)
	{
		_hwnd = CreateWindowEx(0, "static", string.Empty, WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN | WS_CLIPSIBLINGS, 0, 0, 1, 1, hwndParent.Handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
		return new HandleRef(this, _hwnd);
	}

	protected override void DestroyWindowCore(HandleRef hwnd)
	{
		DestroyWindow(hwnd.Handle);
		_hwnd = IntPtr.Zero;
	}

	protected override IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		if (msg == WM_SIZE)
		{
			FitDevToolsWindow();
		}
		return base.WndProc(hwnd, msg, wParam, lParam, ref handled);
	}

	// Client size of the host in device pixels (what CEF's SetAsChild expects).
	public void GetClientSize(out int width, out int height)
	{
		width = 0;
		height = 0;
		if (_hwnd != IntPtr.Zero && GetClientRect(_hwnd, out RECT rc))
		{
			width = rc.Right - rc.Left;
			height = rc.Bottom - rc.Top;
		}
	}

	// Keeps the DevTools window (the host's child) filling the host when the panel or splitter is resized.
	public void FitDevToolsWindow()
	{
		if (_hwnd == IntPtr.Zero)
		{
			return;
		}
		IntPtr child = GetWindow(_hwnd, GW_CHILD);
		if (child == IntPtr.Zero)
		{
			return;
		}
		GetClientSize(out int width, out int height);
		SetWindowPos(child, IntPtr.Zero, 0, 0, width, height, SWP_NOZORDER | SWP_NOACTIVATE);
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct RECT
	{
		public int Left;
		public int Top;
		public int Right;
		public int Bottom;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateWindowEx(int exStyle, string className, string windowName, int style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

	[DllImport("user32.dll")]
	private static extern bool DestroyWindow(IntPtr hwnd);

	[DllImport("user32.dll")]
	private static extern bool GetClientRect(IntPtr hwnd, out RECT rect);

	[DllImport("user32.dll")]
	private static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);
}
