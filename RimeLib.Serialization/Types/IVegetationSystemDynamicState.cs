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
	/// VegetationSystemDynamicState, declared in FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IVegetationSystemDynamicState
	{
		/// <remarks>
		/// TransformSpaceProviders: 'UInt32[]' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IList<uint> TransformSpaceProviders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpringTranslations: 'Vec3[]' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IVec3> SpringTranslations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26, Blittable | LayoutImmutable in Kingston, Madden25.<br/>
		/// Default: 0 in FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
