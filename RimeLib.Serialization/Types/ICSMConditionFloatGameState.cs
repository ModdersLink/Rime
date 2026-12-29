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
	/// CSMConditionFloatGameState, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICSMConditionFloatGameState :
		IBWConditional
	{
		/// <remarks>
		/// GameStateFloat: 'AntRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in DAI.<br/>
		/// </remarks>
		IAntRef GameStateFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Comparison: 'FloatGameStateThresholdType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		FloatGameStateThresholdType Comparison
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Threshold: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
