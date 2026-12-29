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
	/// ItemTypeTransactionReporterEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IItemTypeTransactionReporterEntityData :
		IEntityData
	{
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

		/// <remarks>
		/// ValueType: 'TypeInfoRef' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { TypeInfo: null, Asset: null } in Roboto.<br/>
		/// </remarks>
		ITypeInfoRef ValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
