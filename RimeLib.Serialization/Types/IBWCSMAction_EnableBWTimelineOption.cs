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
	/// BWCSMAction_EnableBWTimelineOption, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_EnableBWTimelineOption :
		IBWCSMAction
	{
		/// <remarks>
		/// Subject: 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityProvider? Subject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Option: 'BWTimelineOption' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1533070499 in Morrison.<br/>
		/// </remarks>
		BWTimelineOption Option
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeTimelineTag: 'BWTimelineTagRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { TagHash: 0 } in Morrison.<br/>
		/// </remarks>
		IBWTimelineTagRef ExcludeTimelineTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeTimelineTag: 'BWTimelineTagRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { TagHash: 0 } in Morrison.<br/>
		/// </remarks>
		IBWTimelineTagRef IncludeTimelineTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
