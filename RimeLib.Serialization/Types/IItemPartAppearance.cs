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
	/// ItemPartAppearance, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IItemPartAppearance :
		IAsset
	{
		/// <remarks>
		/// PartType: 'ItemPartType' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IItemPartType? PartType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridesRuntime: 'ItemPartPartyMemberRuntimeAppearance[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IItemPartPartyMemberRuntimeAppearance> OverridesRuntime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultRuntimeRef: 'ItemBlueprintRuntimeRef' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DelayLoadBundleHash: 0, Material: { Packed: 0 }, Sound: null, BodyFallSound: null, OnDisplayTimelines: null } in DAI.<br/>
		/// </remarks>
		IItemBlueprintRuntimeRef DefaultRuntimeRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
