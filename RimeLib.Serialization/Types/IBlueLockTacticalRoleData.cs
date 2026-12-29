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
	/// BlueLockTacticalRoleData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IBlueLockTacticalRoleData :
		IAsset
	{
		/// <remarks>
		/// Shift: 'BlueLockShiftData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IBlueLockShiftData? Shift
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tasks: 'BlueLockTaskScoringData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IBlueLockTaskScoringData> Tasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffensiveWorkRate: 'BlueLockMinMax' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Min: 0.0, Max: 1.0 } in FC26.<br/>
		/// </remarks>
		IBlueLockMinMax OffensiveWorkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensiveWorkRate: 'BlueLockMinMax' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Min: 0.0, Max: 1.0 } in FC26.<br/>
		/// </remarks>
		IBlueLockMinMax DefensiveWorkRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
