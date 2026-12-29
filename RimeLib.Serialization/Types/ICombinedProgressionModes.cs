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
	/// CombinedProgressionModes, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ICombinedProgressionModes :
		ICombatWaypointProgressionMode
	{
		/// <remarks>
		/// ProgressionModes: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> ProgressionModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombinedProgressionModeLogic: 'ProgressionLogic' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ProgressionLogic CombinedProgressionModeLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
