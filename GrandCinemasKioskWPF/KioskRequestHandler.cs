using CefSharp;
using CefSharp.Handler;

namespace GrandCinemasKioskWPF;

// The kiosk server sends index.html without Cache-Control, so Chromium caches it heuristically and the EXE
// kept starting an old frontend (old index.html -> old hashed JS) after a new build was deployed.
// Main-frame page loads therefore always bypass the HTTP cache. Hashed assets (JS/CSS/images) are still
// cached normally, and the browser profile (localStorage, cookies) is never touched.
public class KioskRequestHandler : RequestHandler
{
	private static readonly KioskResourceRequestHandler MainFrameHandler = new KioskResourceRequestHandler();

	protected override IResourceRequestHandler GetResourceRequestHandler(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, bool isNavigation, bool isDownload, string requestInitiator, ref bool disableDefaultHandling)
	{
		if (isNavigation && frame != null && frame.IsMain)
		{
			return MainFrameHandler;
		}
		return null;
	}

	private class KioskResourceRequestHandler : ResourceRequestHandler
	{
		protected override CefReturnValue OnBeforeResourceLoad(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, IRequestCallback callback)
		{
			// CEF refuses a change of request.Flags on a navigation (ERR_INVALID_ARGUMENT). Chromium's HTTP cache
			// honours these request headers instead and fetches the page from the server.
			request.SetHeaderByName("Cache-Control", "no-cache", true);
			request.SetHeaderByName("Pragma", "no-cache", true);
			return CefReturnValue.Continue;
		}
	}
}
