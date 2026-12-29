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
	/// KitDeploymentStats, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IKitDeploymentStats :
		IDataContainer
	{
		/// <remarks>
		/// RedeploymentKit: 'RedeploymentKitType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		RedeploymentKitType RedeploymentKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatsNames: 'CString[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<string> StatsNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
