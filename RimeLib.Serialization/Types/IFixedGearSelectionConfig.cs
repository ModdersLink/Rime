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
	/// FixedGearSelectionConfig, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IFixedGearSelectionConfig
	{
		/// <remarks>
		/// RpmRangesForwardGears: 'FixedRpmRanges' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { range1: { RpmEnd: 0, RpmStart: 0 }, range2: { RpmEnd: 0, RpmStart: 0 }, range3: { RpmEnd: 0, RpmStart: 0 }, range4: { RpmEnd: 0, RpmStart: 0 }, range5: { RpmEnd: 0, RpmStart: 0 }, range6: { RpmEnd: 0, RpmStart: 0 }, range7: { RpmEnd: 0, RpmStart: 0 }, range8: { RpmEnd: 0, RpmStart: 0 }, range9: { RpmEnd: 0, RpmStart: 0 }, range10: { RpmEnd: 0, RpmStart: 0 } } in Glacier, { range1: { RpmStart: 0, RpmEnd: 0 }, range2: { RpmStart: 0, RpmEnd: 0 }, range3: { RpmStart: 0, RpmEnd: 0 }, range4: { RpmStart: 0, RpmEnd: 0 }, range5: { RpmStart: 0, RpmEnd: 0 }, range6: { RpmStart: 0, RpmEnd: 0 }, range7: { RpmStart: 0, RpmEnd: 0 }, range8: { RpmStart: 0, RpmEnd: 0 }, range9: { RpmStart: 0, RpmEnd: 0 }, range10: { RpmStart: 0, RpmEnd: 0 } } in Kingston.<br/>
		/// </remarks>
		IFixedRpmRanges RpmRangesForwardGears
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RpmRangesReverseGears: 'FixedRpmRanges' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { range1: { RpmEnd: 0, RpmStart: 0 }, range2: { RpmEnd: 0, RpmStart: 0 }, range3: { RpmEnd: 0, RpmStart: 0 }, range4: { RpmEnd: 0, RpmStart: 0 }, range5: { RpmEnd: 0, RpmStart: 0 }, range6: { RpmEnd: 0, RpmStart: 0 }, range7: { RpmEnd: 0, RpmStart: 0 }, range8: { RpmEnd: 0, RpmStart: 0 }, range9: { RpmEnd: 0, RpmStart: 0 }, range10: { RpmEnd: 0, RpmStart: 0 } } in Glacier, { range1: { RpmStart: 0, RpmEnd: 0 }, range2: { RpmStart: 0, RpmEnd: 0 }, range3: { RpmStart: 0, RpmEnd: 0 }, range4: { RpmStart: 0, RpmEnd: 0 }, range5: { RpmStart: 0, RpmEnd: 0 }, range6: { RpmStart: 0, RpmEnd: 0 }, range7: { RpmStart: 0, RpmEnd: 0 }, range8: { RpmStart: 0, RpmEnd: 0 }, range9: { RpmStart: 0, RpmEnd: 0 }, range10: { RpmStart: 0, RpmEnd: 0 } } in Kingston.<br/>
		/// </remarks>
		IFixedRpmRanges RpmRangesReverseGears
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OppositeDirGearChangeMaxSpeed: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float OppositeDirGearChangeMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTractionToShiftUp: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float MinTractionToShiftUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
