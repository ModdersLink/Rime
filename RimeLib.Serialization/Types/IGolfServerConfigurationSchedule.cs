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
	/// GolfServerConfigurationSchedule, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfServerConfigurationSchedule
	{
		/// <remarks>
		/// Licenses: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Levels: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Data: 'GolfServerConfigurationData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { willItBuild: 0 } in Talladega.<br/>
		/// </remarks>
		IGolfServerConfigurationData Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
