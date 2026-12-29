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
	/// BWCSMAction_ChoreographerBranch, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_ChoreographerBranch :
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
		/// StopParentActionOnBranch: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool StopParentActionOnBranch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
