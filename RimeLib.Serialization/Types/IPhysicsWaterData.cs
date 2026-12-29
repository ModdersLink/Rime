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
	/// PhysicsWaterData, declared in Beyond, Excalibur, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPhysicsWaterData :
		IDataContainer
	{
		/// <remarks>
		/// WaterMeshes: 'FBPhysicsMeshData[]' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IFBPhysicsMeshData?> WaterMeshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
