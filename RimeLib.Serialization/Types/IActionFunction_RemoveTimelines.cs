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
	/// ActionFunction_RemoveTimelines, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IActionFunction_RemoveTimelines :
		IActionFunctionEvent
	{
		/// <remarks>
		/// Who: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? Who
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tag: 'BWTimelineTagRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { TagHash: 0 } in Beyond.<br/>
		/// </remarks>
		IBWTimelineTagRef Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineHash: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint TimelineHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
