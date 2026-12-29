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
	/// TerrainDecalComponentData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ITerrainDecalComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// PhysicsMaterial: 'MaterialDecl' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { Packed: 0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IMaterialDecl PhysicsMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
