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
	/// ModelCullStaticState, declared in FC25, FC26, Madden25, Madden26, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
	/// </remarks>
	public interface IModelCullStaticState
	{
		/// <remarks>
		/// Models: 'ModelHandle[]' in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
		/// </remarks>
		IList<IModelHandle> Models
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
