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
	/// TacticalBrainComponentBaseData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ITacticalBrainComponentBaseData :
		IGameComponentData
	{
		/// <remarks>
		/// AnimationBinding: 'TacticalBrainComponentBinding' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { CanStrafe: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI.<br/>
		/// </remarks>
		ITacticalBrainComponentBinding AnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
