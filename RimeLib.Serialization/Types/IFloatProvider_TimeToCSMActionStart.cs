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
	/// FloatProvider_TimeToCSMActionStart, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IFloatProvider_TimeToCSMActionStart :
		IFloatProvider
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineTag: 'BWTimelineTagRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { TagHash: 0 } in Morrison.<br/>
		/// </remarks>
		IBWTimelineTagRef TimelineTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionTag: 'CSMActionTag' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Hash: 0 } in Morrison.<br/>
		/// </remarks>
		ICSMActionTag ActionTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeApplyAtEndActions: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IncludeApplyAtEndActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnNormalizedTime: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ReturnNormalizedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
