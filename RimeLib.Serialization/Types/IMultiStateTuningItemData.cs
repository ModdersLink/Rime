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
	/// MultiStateTuningItemData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of TuningItemData.TuningSetting: 0 in Excalibur.<br/>
	/// Default of TuningItemData.MaxValue: 0 in Excalibur.<br/>
	/// </remarks>
	public interface IMultiStateTuningItemData :
		ITuningItemData
	{
		/// <remarks>
		/// GlobalAssetListIndices: 'UInt32[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<uint> GlobalAssetListIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
