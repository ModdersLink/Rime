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
	/// PVZServerConfigurationSchedule, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZServerConfigurationSchedule
	{
		/// <remarks>
		/// Licenses: 'CString[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Levels: 'CString[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<string> Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'PVZServerConfigurationData' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { ScoreMultiplier: 1 } in PVZGW2.<br/>
		/// </remarks>
		IPVZServerConfigurationData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
