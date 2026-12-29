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
	/// SensingExtraSpawnData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISensingExtraSpawnData :
		IDynamicContentExtraSpawnData
	{
		/// <remarks>
		/// SenseContainerOverride: 'SenseDataContainer' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISenseDataContainer? SenseContainerOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingInformationSpawnStateType: 'InfoSpawnStateType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		InfoSpawnStateType SensingInformationSpawnStateType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
