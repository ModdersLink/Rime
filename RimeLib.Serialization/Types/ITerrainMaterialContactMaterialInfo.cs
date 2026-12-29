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
	/// TerrainMaterialContactMaterialInfo, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Incom, Walrus, ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface ITerrainMaterialContactMaterialInfo
	{
		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { Packed: 0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyId: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int PropertyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
