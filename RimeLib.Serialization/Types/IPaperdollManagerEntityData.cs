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
	/// PaperdollManagerEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IPaperdollManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// PaperdollTransform: 'LinearTransform' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in DAI.<br/>
		/// </remarks>
		ILinearTransform PaperdollTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaperdollPrefab: 'SpatialPrefabBlueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialPrefabBlueprint? PaperdollPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameHash: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint NameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
