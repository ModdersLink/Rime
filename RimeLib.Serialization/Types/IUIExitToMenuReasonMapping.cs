///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// UIExitToMenuReasonMapping, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IUIExitToMenuReasonMapping
	{
		/// <summary>
		/// The type of UIExitToMenuReasonMapping.OnlineReasons, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Incom, Walrus.<br/>
		/// IList&lt;ExitToMenuReason&gt;: 'ExitToMenuReason[]' from Whiteshark.<br/>
		/// </remarks>
		public union OnlineReasonsUnion(IList<int>, IList<ExitToMenuReason>);

		/// <remarks>
		/// OnlineReasons: 'Int32[]' in Incom, Walrus, 'ExitToMenuReason[]' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		OnlineReasonsUnion OnlineReasons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIReason: 'UIExitToMenuReason' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		UIExitToMenuReason UIReason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
