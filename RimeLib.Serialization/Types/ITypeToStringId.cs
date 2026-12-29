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
	/// TypeToStringId, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ITypeToStringId
	{
		/// <remarks>
		/// ValueType: 'TypeInfoRef' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Excalibur, { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		ITypeInfoRef ValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StringID: 'CString' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		string StringID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemTypeHash: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint ItemTypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
