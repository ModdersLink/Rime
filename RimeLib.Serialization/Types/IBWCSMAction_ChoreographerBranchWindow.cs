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
	/// BWCSMAction_ChoreographerBranchWindow, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_ChoreographerBranchWindow :
		IChoreographerBranchTimelineAction
	{
		/// <remarks>
		/// ActionIdentifier: 'ActionIdentifier' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: { Tags: null }, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", ActionIndex: -1, Alias: -1, IgnoreNoInputActions: false } in Beyond.<br/>
		/// </remarks>
		new IActionIdentifier ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraData: 'ChoreographerBranchExtraData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IChoreographerBranchExtraData? ExtraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeTags: 'ChoreographerActionTagList' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Tags: null } in Beyond, Morrison.<br/>
		/// </remarks>
		IChoreographerActionTagList ExcludeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BufferTime: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		new float BufferTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
