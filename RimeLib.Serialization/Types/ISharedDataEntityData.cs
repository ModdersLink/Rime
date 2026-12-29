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
	/// SharedDataEntityData, declared in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISharedDataEntityData :
		IEntityData
	{
		/// <remarks>
		/// FloatInput: 'Float32' in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Havana, Pamplona, Tunguska, Warsaw, Blittable in FC26.<br/>
		/// Default: 0.0 in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// </remarks>
		float FloatInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformInput: 'LinearTransform' in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, FC25, Havana, Pamplona, Tunguska, Warsaw, Blittable in FC26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// </remarks>
		ILinearTransform TransformInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntInput: 'Int32' in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Havana, Pamplona, Tunguska, Warsaw, Blittable in FC26.<br/>
		/// Default: 0 in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// </remarks>
		int IntInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolInput: 'Boolean' in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, FC25, Havana, Pamplona, Tunguska, Warsaw, Blittable in FC26.<br/>
		/// Default: false in Casablanca, FC25, FC26, Havana, Pamplona, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool BoolInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
