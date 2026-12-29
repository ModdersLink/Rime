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
	/// BWAutoTargetingComponentData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWAutoTargetingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AnimationBinding: 'BWAutoTargetingComponentBinding' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { LookAtTargetPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI.<br/>
		/// </remarks>
		IBWAutoTargetingComponentBinding AnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManualTargetingInputOverride: 'EntryInputOverrideData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { InputMapping: null } in DAI.<br/>
		/// </remarks>
		IEntryInputOverrideData ManualTargetingInputOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
