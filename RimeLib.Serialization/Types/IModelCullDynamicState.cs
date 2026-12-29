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
	/// ModelCullDynamicState, declared in FC25, FC26, Madden25, Madden26, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
	/// </remarks>
	public interface IModelCullDynamicState
	{
		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, PVZGW3, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullId: 'CullIdHandle' in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, PVZGW3.<br/>
		/// </remarks>
		ICullIdHandle CullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
