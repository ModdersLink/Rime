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
	/// AISharedSpawnPoolData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IAISharedSpawnPoolData :
		IEntityData
	{
		/// <remarks>
		/// InitialMaxPoolSize: 'UInt32[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<uint> InitialMaxPoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
