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
	/// AudioVibrationChannelAssets, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25.<br/>
	/// </remarks>
	public interface IAudioVibrationChannelAssets
	{
		/// <remarks>
		/// Assets: 'VibrationAssetData[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IVibrationAssetData> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VibrationChannel: 'VibrationChannel' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		VibrationChannel VibrationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
