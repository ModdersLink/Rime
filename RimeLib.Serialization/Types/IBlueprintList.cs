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
	/// BlueprintList, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IBlueprintList
	{
		/// <remarks>
		/// Color: 'Vec3' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Pamplona.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintsPerGridSquare: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1 in Pamplona.<br/>
		/// </remarks>
		int BlueprintsPerGridSquare
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprints: 'Blueprint[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IBlueprint?> Blueprints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintsOnePerSquare: 'Blueprint[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IBlueprint?> BlueprintsOnePerSquare
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
