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
	/// EngramBoolCollection, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IEngramBoolCollection
	{
		/// <remarks>
		/// OwnerNameBools: 'OwnerNameBoolPair[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IOwnerNameBoolPair> OwnerNameBools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolCollectionId: 'UInt32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		uint BoolCollectionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
