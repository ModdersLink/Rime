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
	/// TypeInfoFieldEnumValue, declared in Casablanca, Incom, PVZGW3, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface ITypeInfoFieldEnumValue :
		ITypeInfoFieldValue
	{
		/// <summary>
		/// The type of TypeInfoFieldEnumValue.Value, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Casablanca, Incom, Walrus.<br/>
		/// BoxedValueRef: 'BoxedValueRef' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union ValueUnion(uint, BoxedValueRef);

		/// <remarks>
		/// Value: 'UInt32' in Casablanca, Incom, Walrus, 'BoxedValueRef' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		new ValueUnion Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumInfo: 'TypeRef' in Casablanca, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		TypeRef EnumInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
