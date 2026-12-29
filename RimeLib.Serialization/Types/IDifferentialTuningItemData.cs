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
	/// DifferentialTuningItemData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IDifferentialTuningItemData :
		IPerformanceModificationItemData
	{
		/// <remarks>
		/// DifferentialTuning: 'DifferentialTuningConfigData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IDifferentialTuningConfigData? DifferentialTuning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalAssetListIndex: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint GlobalAssetListIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DifferentialSetting: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 5 in Genesis.<br/>
		/// </remarks>
		uint DifferentialSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
