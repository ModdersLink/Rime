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
	/// FBMorphDynamicField, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IFBMorphDynamicField
	{
		/// <remarks>
		/// Data: 'BoxedValueRef' in FC25, FC26, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Madden26.<br/>
		/// </remarks>
		BoxedValueRef Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hash: 'UInt32' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// </remarks>
		uint Hash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
